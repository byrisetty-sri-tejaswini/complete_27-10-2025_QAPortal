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
        private readonly IHttpContextAccessor httpContextAccessor;

        public UserService(
            IUserRepository userRepository,
            IGenericRepository<ApprovalRequest> approvalRepository,
            IGenericRepository<Question> questionRepository,
            IGenericRepository<Answer> answerRepository,
            IBaseService baseService,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _userRepository = userRepository;
            _approvalRepository = approvalRepository;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _baseService = baseService;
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

            return _mapper.Map<UserDTO>(user);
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

                user.Role = newRole;
            }

            if (userUpdateDTO.IsApproved.HasValue)
            {
                user.IsApproved = userUpdateDTO.IsApproved.Value;
            }
            await _userRepository.UpdateAsync(user);

            return _mapper.Map<UserDTO>(user);
        }

        public async Task DeleteUser(int id, int currentUserId, string currentUserRole)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User  not found.");
            }

            if (currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("Only admins can delete users.");
            }

            await _userRepository.DeleteAsync(user);
        }

        public async Task<bool> EndConversationAsync(int questionId, int userId, string userRole)
        {
            if (userRole != UserRole.Admin.ToString())
            {
                var question = await _questionRepository.GetByIdAsync(questionId);
                if (question == null || question.UserId != userId)
                {
                    throw new UnauthorizedAccessException("Only admins or question owners can end conversations.");
                }
            }

            var questionToEnd = await _questionRepository.GetByIdAsync(questionId);
            if (questionToEnd == null)
            {
                throw new KeyNotFoundException($"Question with ID {questionId} not found.");
            }

            questionToEnd.IsEnded = true;  
            await _questionRepository.UpdateAsync(questionToEnd);  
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
