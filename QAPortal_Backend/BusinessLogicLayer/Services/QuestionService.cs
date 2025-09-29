using AutoMapper;
using Microsoft.EntityFrameworkCore;  // For AnyAsync, ToListAsync, FirstOrDefaultAsync, OrderByDescending on IQueryable
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class QuestionService(IQuestionRepository _questionRepository,IAnswerRepository _answerRepository,IMapper _mapper) : IQuestionService
    {
        public async Task<List<QuestionDTO>> GetOnlyAllQuestions()
        {
            var questions = await _questionRepository
                .GetQueryableWithUser()  
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<QuestionDTO>>(questions);
        }

        public async Task<List<QuestionDTO>> GetAllQuestions()
        {
            var questions = await _questionRepository
                .GetQueryableWithAnswers()  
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
    }
}
