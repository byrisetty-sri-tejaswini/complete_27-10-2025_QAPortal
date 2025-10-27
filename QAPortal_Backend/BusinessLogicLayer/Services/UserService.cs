using AutoMapper;
using Microsoft.EntityFrameworkCore;  // For AnyAsync, ToListAsync, FirstOrDefaultAsync on IQueryable
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.Shared.Enums;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class UserService : BaseService, IUserService

    {
        private readonly IUserRepository _userRepository;
        private readonly IGenericRepository<ApprovalRequest> _approvalRepository;
        private readonly IGenericRepository<Question> _questionRepository;
        private readonly IGenericRepository<Answer> _answerRepository;
        private readonly IBaseService _baseService;
        private readonly IMapper _mapper;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IApprovalRepository _approvalRepo;

        public UserService(
            IUserRepository userRepository,
            IGenericRepository<ApprovalRequest> approvalRepository,
            IGenericRepository<Question> questionRepository,
            IGenericRepository<Answer> answerRepository,
            IBaseService baseService,
            IMapper mapper,
            IApprovalRepository approvalRepo,
            IPushNotificationService pushNotificationService,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _userRepository = userRepository;
            _approvalRepository = approvalRepository;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _baseService = baseService;
            _approvalRepo = approvalRepo;
            _pushNotificationService = pushNotificationService;
            _mapper = mapper;
        }

        public async Task<UserDTO> GetUserProfileAsync(int userId)
        {
            var currentUserId = _baseService.GetUserId();
            var currentUserRole = _baseService.GetUserRole();
            if (currentUserId != userId && currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("You can only view your own profile or as an admin.");
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {userId} not found.");
            }

            var userDto = _mapper.Map<UserDTO>(user);

            userDto.PostApprovalStatus = await _approvalRepo.GetLatestApprovalStatusAsync(userId, "PostingPermission");

            userDto.AdminApprovalStatus = await _approvalRepo.GetLatestApprovalStatusAsync(userId, "Role");


            return userDto;
        }


        public async Task<List<UserDTO>> GetAllUsers()
        {
            var users = await _userRepository.GetAll().ToListAsync();
            return _mapper.Map<List<UserDTO>>(users);
        }

        public async Task<List<UserDTO>> GetAllUsersForApproval()
        {
            var pendingUserIds = await _approvalRepository
                .GetAll()
                .Where(ar => ar.ApprovalType == "PostingPermission" && ar.Status == "Pending")
                .Select(ar => ar.UserId)
                .ToListAsync();

            if (!pendingUserIds.Any())
            {
                return new List<UserDTO>();
            }

            var users = await _userRepository
                .GetAll()
                .Where(u => pendingUserIds.Contains(u.Id) && !u.IsApproved && u.Role != UserRole.Admin)
                .ToListAsync();

            return _mapper.Map<List<UserDTO>>(users);
        }

        public async Task<bool> ApproveUser(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {userId} not found.");
            }

            var pendingRequest = await _approvalRepository
                .GetAll()
                .FirstOrDefaultAsync(ar => ar.UserId == userId && ar.Status == "Pending" && ar.ApprovalType == "PostingPermission");

            if (pendingRequest == null)
            {
                throw new InvalidOperationException("No pending approval request found.");
            }

            user.IsApproved = true;
            await _userRepository.UpdateAsync(user);

            pendingRequest.Status = "Approved";
            pendingRequest.ApprovedAt = DateTime.UtcNow;
            await _approvalRepository.UpdateAsync(pendingRequest);

            await _pushNotificationService.SendNotificationAsync(userId, new NotificationPayloadDTO
            {
                Title = "Post Permission Approved! ",
                Body = "You can now create posts in the Q&A Portal",
                Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                Url = "/dashboard"
            });
            return true;
        }

        public async Task<UserDTO> GetUserById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {id} not found.");
            }

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> UpdateUser(int id, UserUpdateDTO userUpdateDTO)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User  not found.");
            }

            var currentUserId = GetUserId();
            var currentUserRole = GetUserRole();
            bool wasUpdated = false;
            string updateMessage = "Your account has been updated by admin";

            bool usernameChanged = false;
            bool emailChanged = false;
            bool roleChanged = false;
            bool approvalChanged = false;

            if (!string.IsNullOrEmpty(userUpdateDTO.Username) && userUpdateDTO.Username != user.Username)
            {
                var usernameExists = await _userRepository
                    .GetQueryableByUsername(userUpdateDTO.Username)
                    .AnyAsync(u => u.Id != id);
                if (usernameExists)
                {
                    throw new InvalidOperationException("Username already exists.");
                }
                user.Username = userUpdateDTO.Username;
                usernameChanged = true;
                wasUpdated = true;
            }

            if (!string.IsNullOrEmpty(userUpdateDTO.Email) && userUpdateDTO.Email != user.Email)
            {
                var emailExists = await _userRepository
                    .GetQueryableByEmail(userUpdateDTO.Email)
                    .AnyAsync(u => u.Id != id);
                if (emailExists)
                {
                    throw new InvalidOperationException("Email already exists.");
                }
                user.Email = userUpdateDTO.Email;
            }

            if (!string.IsNullOrEmpty(userUpdateDTO.Role))
            {
                var newRole = Enum.Parse<UserRole>(userUpdateDTO.Role);

                if (user.Role == UserRole.Admin && newRole != UserRole.Admin)
                {
                    var adminCount = await _userRepository.GetAll()
                        .Where(u => u.Role == UserRole.Admin && u.Id != id)
                        .CountAsync();

                    if (adminCount == 0)
                    {
                        throw new InvalidOperationException("Cannot remove the last admin user.");
                    }
                }
                if (newRole != user.Role)
                {
                    user.Role = newRole;
                    roleChanged = true;
                    wasUpdated = true;
                }
            }

            if (userUpdateDTO.IsApproved.HasValue)
            {
                if (userUpdateDTO.IsApproved.Value != user.IsApproved)
                {
                    user.IsApproved = userUpdateDTO.IsApproved.Value;
                    approvalChanged = true;
                    wasUpdated = true;
                }
            }

            var messages = new List<string>();
            if (usernameChanged) messages.Add("username");
            if (roleChanged) messages.Add("role");
            if (approvalChanged) messages.Add(user.IsApproved ? "post approval granted" : "post approval revoked");

            updateMessage = $"Your {string.Join(", ", messages)} has been updated by admin.";

            await _userRepository.UpdateAsync(user);

            if (wasUpdated)
            {
                await _pushNotificationService.SendNotificationAsync(id, new NotificationPayloadDTO
                {
                    Title = "Account Updated",
                    Body = updateMessage,
                    Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                    Url = "/dashboard"
                });
            }

            return _mapper.Map<UserDTO>(user);
        }

        public async Task DeleteUser(int id, int currentUserId, string currentUserRole)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User  not found.");
            }

            try
            {
                await _pushNotificationService.SendNotificationAsync(id, new NotificationPayloadDTO
                {
                    Title = "Account Deleted",
                    Body = "Your account has been deleted by an admin.",
                    Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                    Url = "/login"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send deletion notification: {ex.Message}");
            }

            await _userRepository.DeleteAsync(user);
        }

        public async Task<bool> EndConversationAsync(int questionId, int userId, string userRole)
        {
            var questionToEnd = await _questionRepository.GetByIdAsync(questionId);
            if (questionToEnd == null)
            {
                throw new KeyNotFoundException($"Question with ID {questionId} not found.");
            }

            questionToEnd.IsEnded = true;
            await _questionRepository.UpdateAsync(questionToEnd);

            try
            {
                await _pushNotificationService.SendNotificationAsync(questionId, new NotificationPayloadDTO
                {
                    Title = "Conversation Ended for your Question ",
                    Body = "Your Question Conversation is Ended by admin",
                    Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                    Url = "/dashboard"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send deletion notification: {ex.Message}");
            }

            return true;
        }

        public async Task SendPostRequestAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User doesn't exist.");
            }

            var existingPending = await _approvalRepository
                .GetAll()
                .AnyAsync(ar => ar.UserId == userId && ar.Status == "Pending" && ar.ApprovalType == "PostingPermission");

            if (existingPending)
            {
                throw new InvalidOperationException("Post approval request already pending.");
            }

            var request = new ApprovalRequest
            {
                UserId = userId,
                ApprovalType = "PostingPermission",
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            await _approvalRepository.AddAsync(request);


            var adminUsers = await _userRepository.GetAdminAsync();
            foreach (var admin in adminUsers)
            {
                await _pushNotificationService.SendNotificationAsync(admin.Id, new NotificationPayloadDTO
                {
                    Title = "Requesting Post Approval",
                    Body = $"Need access to ask questions please approve post request access for UserID: '{admin.Id}'",
                    Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                    Url = "/dashboard/approval"
                });
            }
        }

        public async Task<List<QuestionDTO>> GetUserQuestionsAsync(int userId)
        {
            var currentUserId = _baseService.GetUserId();
            var currentUserRole = _baseService.GetUserRole();
            if (currentUserId != userId && currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("You can only view your own questions or as an admin.");
            }

            var questions = await _questionRepository
                .GetAll()
                .Where(q => q.UserId == userId)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }

        public async Task<List<AnswerDTO>> GetUserAnswersAsync(int userId)
        {
            var currentUserId = _baseService.GetUserId();
            var currentUserRole = _baseService.GetUserRole();
            if (currentUserId != userId && currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("You can only view your own answers or as an admin.");
            }

            var answers = await _answerRepository
                .GetAll()
                .Where(a => a.UserId == userId)
                .ToListAsync();

            return _mapper.Map<List<AnswerDTO>>(answers);
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
