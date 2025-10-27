using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class QuestionService(IQuestionRepository _questionRepository, IPushNotificationService _pushNotificationService, IAnswerRepository _answerRepository, IMapper _mapper, IVoteService _voteService) : IQuestionService
    {
        public async Task<List<QuestionDTO>> GetOnlyAllQuestions()
        {
            var questions = await _questionRepository
                .GetQueryableWithUser()
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }

        public async Task<List<QuestionDTO>> GetApprovedQuestions()
        {
            var questions = await _questionRepository
                .GetQueryableWithUser()
                .Where(q => q.Status == "approved")
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }

        public async Task<List<QuestionDTO>> GetPendingQuestions()
        {
            var questions = await _questionRepository
                .GetQueryableWithUser()
                .Where(q => q.Status == "pending")
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }


        public async Task<QuestionDTO> GetQuestion(int id)
        {
            var question = await _questionRepository
                .GetQueryableWithAnswers()
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
            {
                throw new KeyNotFoundException($"Question with ID {id} not found.");
            }

            return _mapper.Map<QuestionDTO>(question);
        }

        public async Task<QuestionDTO> CreateQuestion(QuestionCreateDTO questionCreateDTO, int userId)
        {
            if (string.IsNullOrEmpty(questionCreateDTO.Title) || string.IsNullOrEmpty(questionCreateDTO.Content))
            {
                throw new ArgumentException("Title and Content are required.");
            }

            var question = _mapper.Map<Question>(questionCreateDTO);
            question.UserId = userId;
            question.CreatedAt = DateTime.UtcNow;
            question.IsEnded = false;
            question.Status = "pending";

            await _questionRepository.AddAsync(question);
            return _mapper.Map<QuestionDTO>(question);

        }
        public async Task<QuestionDTO> UpdateQuestion(int id, QuestionCreateDTO questionCreateDTO, int userId, string userRole)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                throw new InvalidOperationException("Question not found.");
            }

            if (userRole != "Admin" && question.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or the question owner can update questions.");
            }

            if (!string.IsNullOrEmpty(questionCreateDTO.Title))
            {
                question.Title = questionCreateDTO.Title;
            }
            if (!string.IsNullOrEmpty(questionCreateDTO.Content))
            {
                question.Content = questionCreateDTO.Content;
            }

            await _questionRepository.UpdateAsync(question);

            return _mapper.Map<QuestionDTO>(question);
        }

        public async Task DeleteQuestion(int id, int userId, string userRole)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                throw new InvalidOperationException("Question not found.");
            }

            if (userRole != "Admin" && question.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or the question owner can delete questions.");
            }

            var answers = await _answerRepository.GetQueryableByQuestionId(question.Id).ToListAsync();
            foreach (var answer in answers)
            {
                await _answerRepository.DeleteAsync(answer);
            }

            await _questionRepository.DeleteAsync(question);
        }

        public async Task<bool> EndConversationAsync(int questionId, int userId, string userRole)
        {
            var question = await _questionRepository.GetByIdAsync(questionId);
            if (question == null)
            {
                throw new KeyNotFoundException($"Question with ID {questionId} not found.");
            }

            if (userRole != "Admin" && question.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or question owners can end conversations.");
            }

            question.IsEnded = true;

            await _questionRepository.UpdateAsync(question);
            return true;
        }

        public async Task<List<QuestionDTO>> GetQuestionsByUserIdAsync(int userId)
        {

            var questions = await _questionRepository
                .GetQueryableByUserId(userId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }
        public async Task UpdateQuestionStatus(QuestionStatusUpdateDTO statusUpdate)
        {
            var question = await _questionRepository.GetByIdAsync(statusUpdate.QuestionId);
            if (question == null)
            {
                throw new KeyNotFoundException($"Question with ID {statusUpdate.QuestionId} not found.");
            }

            if (statusUpdate.Status != "approved" && statusUpdate.Status != "rejected")
            {
                throw new ArgumentException("Status must be either 'approved' or 'rejected'.");
            }

            var prevStatus = question.Status;
            question.Status = statusUpdate.Status;
            if (statusUpdate.Status == "rejected")
            {
                question.RejectionComment = statusUpdate.RejectionComment;
            }
            else
            {
                // Clear rejection comment if status is approved
                question.RejectionComment = null;
            }
            await _questionRepository.UpdateAsync(question);

            if (prevStatus != statusUpdate.Status && question.UserId.HasValue)
            {
                if (statusUpdate.Status == "approved")
                {
                    await _pushNotificationService.SendNotificationAsync(question.UserId.Value, new NotificationPayloadDTO
                    {
                        Title = "Question Approved!",
                        Body = $"Your question '{question.Title}' has been approved",
                        Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                        Url = $"/questions/{question.Id}"
                    });
                }
                else if (statusUpdate.Status == "rejected")
                {
                    await _pushNotificationService.SendNotificationAsync(question.UserId.Value, new NotificationPayloadDTO
                    {
                        Title = "Question Rejected",
                        Body = $"Your question '{question.Title}' was rejected. Check dashboard for details.",
                        Icon = "https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg",
                        Url = "/dashboard"
                    });
                }

            }
        }
        public async Task<QuestionDTO> GetQuestionWithVotes(int id, int? userId = null)
        {
            var question = await _questionRepository
                .GetQueryableWithAnswers()
                .Include(q => q.Answers)
                    .ThenInclude(a => a.User)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.Comments)
                        .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
            {
                throw new KeyNotFoundException($"Question with ID {id} not found.");
            }

            var questionDTO = _mapper.Map<QuestionDTO>(question);

            // For each answer, get vote counts and user vote
            foreach (var answer in questionDTO.Answers)
            {
                answer.Upvotes = await _voteService.GetUpvoteCountAsync(answer.Id);
                answer.Downvotes = await _voteService.GetDownvoteCountAsync(answer.Id);

                if (userId.HasValue)
                {
                    answer.UserVote = await _voteService.GetUserVoteAsync(userId.Value, answer.Id);
                }
                else
                {
                    answer.UserVote = null;
                }
            }

            return questionDTO;
        }
    }
}
