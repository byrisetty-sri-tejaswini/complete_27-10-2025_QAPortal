using AutoMapper;
using QAPortal_Backend.DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Interfaces;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class AnswerService : IAnswerService
    {
        private readonly IAnswerRepository _answerRepository;
        private readonly IMapper _mapper;
        private readonly IVoteService _voteService;

        public AnswerService(IAnswerRepository answerRepository, IMapper mapper, IVoteService voteService)
        {
            _answerRepository = answerRepository;
            _mapper = mapper;
            _voteService = voteService;
        }

        public async Task<List<AnswerDTO>> GetAnswersByQuestionIdAsync(int questionId, int? currentUserId = null)
        {
            var answers = await _answerRepository
                .GetQueryableByQuestionId(questionId)
                .Include(a => a.User)
                .Include(a => a.Question)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            var answerDtos = _mapper.Map<List<AnswerDTO>>(answers);

            foreach (var dto in answerDtos)
            {
                dto.Upvotes = await _voteService.GetUpvoteCountAsync(dto.Id);
                dto.Downvotes = await _voteService.GetDownvoteCountAsync(dto.Id);

                if (currentUserId.HasValue)
                {
                    dto.UserVote = await _voteService.GetUserVoteAsync(dto.Id, currentUserId.Value);
                }
            }
            return _mapper.Map<List<AnswerDTO>>(answers);
        }

        public async Task<AnswerDTO> GetAnswerByIdAsync(int id)
        {
            var answer = await _answerRepository.GetQueryableWithUserAndQuestion().FirstOrDefaultAsync(a => a.Id == id);
            if (answer == null)
            {
                throw new KeyNotFoundException($"Answer with ID {id} not found.");
            }
            return _mapper.Map<AnswerDTO>(answer);
        }

        public async Task<AnswerDTO> CreateAnswerAsync(AnswerCreateDTO dto, int userId, int questionId)
        {
            if (string.IsNullOrEmpty(dto.Content))
            {
                throw new ArgumentException("Content is required.");
            }
            var answer = _mapper.Map<Answer>(dto);
            answer.UserId = userId;
            answer.QuestionId = questionId;
            answer.CreatedAt = DateTime.UtcNow;
            await _answerRepository.AddAsync(answer);
            return _mapper.Map<AnswerDTO>(answer);
        }

        public async Task<AnswerDTO> UpdateAnswerAsync(int id, AnswerCreateDTO answerCreateDTO, int userId, string userRole)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
            {
                Console.WriteLine(id);
                throw new Exception("Answer not found.");
            }

            if (userRole != "Admin" && answer.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or the answer owner can update answers.");
            }

            _mapper.Map(answerCreateDTO, answer);
            await _answerRepository.UpdateAsync(answer);
            return _mapper.Map<AnswerDTO>(answer);
        }

        public async Task DeleteAnswerAsync(int id, int userId, string userRole)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
            {
                throw new InvalidOperationException("Answer not found.");
            }
            if (userRole != "Admin" && answer.UserId != userId)
            {
                throw new UnauthorizedAccessException("Only admins or answer owners can delete.");
            }
            await _answerRepository.DeleteAsync(answer);
        }

        public async Task<bool> AnswerExistsAsync(int id)
        {
            return await _answerRepository.GetAll().AnyAsync(a => a.Id == id);
        }
        public async Task<List<AnswerDTO>> GetAnswersByUserIdAsync(int userId)
        {
            var answers = await _answerRepository
                .GetQueryableByUserId(userId)
                .Include(a => a.Question)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return _mapper.Map<List<AnswerDTO>>(answers);
        }
    }
}