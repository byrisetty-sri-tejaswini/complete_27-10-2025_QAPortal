using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.Enums;
using Org.BouncyCastle.Asn1.IsisMtt.X509;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly IApprovalRepository _approvalRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly IMapper _mapper;

        public ApprovalService(
            IApprovalRepository approvalRepository,
            IUserRepository userRepository,
    IPushNotificationService pushNotificationService,
            IMapper mapper)
        {
            _approvalRepository = approvalRepository;
            _userRepository = userRepository;
            _pushNotificationService = pushNotificationService;
            _mapper = mapper;
        }
        public async Task<UserDTO> RequestAdminApproval(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {userId} not found.");
            }

            var hasPendingRequest = await _approvalRepository
                .GetQueryableByUserIdAndApprovalType(userId, "Role")
                .AnyAsync(ar => ar.Status == "Pending" && ar.ApprovalType == "Role");

            if (hasPendingRequest)
            {
                throw new InvalidOperationException("Admin approval request already pending.");
            }

            var anyAdmins = await _userRepository.GetQueryableByRole(UserRole.Admin).AnyAsync();

            var approvalRequest = new ApprovalRequest
            {
                UserId = userId,
                ApprovalType = "Role",
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            if (!anyAdmins)
            {
                approvalRequest.Status = "Approved";
                approvalRequest.ApprovedAt = DateTime.UtcNow;
                user.Role = UserRole.Admin;
                user.IsApproved = true;
                await _userRepository.UpdateAsync(user);
            }

            await _approvalRepository.AddAsync(approvalRequest);
            await _approvalRepository.SaveAsync();


            var adminUsers = await _userRepository.GetAdminAsync();
            foreach (var admin in adminUsers)
            {
                await _pushNotificationService.SendNotificationAsync(admin.Id, new NotificationPayloadDTO
                {
                    Title = "Requesting Admin Approval",
                    Body = $"Please approve Admin request access for UserID: '{userId}'",
                    Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                    Url = "/dashboard/roleapproval"
                });
            }

            return _mapper.Map<UserDTO>(user);
        }
        public async Task<UserDTO> ApproveAdminRequest(int approvalId, int approvedByUserId)
        {
            var approvalRequest = await _approvalRepository.GetByIdAsync(approvalId);


            if (approvalRequest == null || approvalRequest.Status != "Pending")
            {
                throw new InvalidOperationException("No pending admin approval request found.");
            }

            if (!approvalRequest.UserId.HasValue)
            {
                throw new InvalidOperationException("Approval request does not have a valid UserId.");
            }
            var user = await _userRepository.GetByIdAsync(approvalRequest.UserId.Value);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {approvalRequest.UserId} not found.");
            }
            approvalRequest.Status = "Approved";
            approvalRequest.ApprovedAt = DateTime.UtcNow;
            user.Role = UserRole.Admin;
            user.IsApproved = true;

            await _userRepository.UpdateAsync(user);
            await _approvalRepository.UpdateAsync(approvalRequest);

            await _pushNotificationService.SendNotificationAsync(approvalRequest.UserId.Value, new NotificationPayloadDTO
            {
                Title = "Admin Role Approved!",
                Body = "Congratulations! You are now an admin",
                Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                Url = "/admin"
            });


            return _mapper.Map<UserDTO>(user);
        }

        public async Task<List<ApprovalRequestDTO>> GetPendingRoleRequests()
        {
            var requests = await _approvalRepository
                .GetQueryablePendingRoleRequests()
                .ToListAsync();

            return _mapper.Map<List<ApprovalRequestDTO>>(requests);
        }
    }
}
