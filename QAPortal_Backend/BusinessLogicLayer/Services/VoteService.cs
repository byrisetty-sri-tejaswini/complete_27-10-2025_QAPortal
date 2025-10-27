// QAPortal_Backend.BusinessLogicLayer.Services/VoteService.cs
using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;
using AutoMapper;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class VoteService : IVoteService
    {
        private readonly IVoteRepository _voteRepository;
        private readonly IAnswerRepository _answerRepository;
        private readonly IMapper _mapper;

        public VoteService(IVoteRepository voteRepository, IAnswerRepository answerRepository, IMapper mapper)
        {
            _voteRepository = voteRepository;
            _answerRepository = answerRepository;
            _mapper = mapper;
        }

        public async Task<int> GetUpvoteCountAsync(int answerId)
        {
            return await _voteRepository.GetVoteCountAsync(answerId, "up");
        }

        public async Task<int> GetDownvoteCountAsync(int answerId)
        {
            return await _voteRepository.GetVoteCountAsync(answerId, "down");
        }

        public async Task<VoteDTO> GetUserVoteAsync(int userId, int answerId)
        {
            var vote = await _voteRepository.GetVoteByUserAndAnswerAsync(userId, answerId);
            Console.WriteLine($"{{ answerIdd: {answerId}, userId: {userId} }}");
            return vote != null ? _mapper.Map<VoteDTO>(vote) : null;
        }
        // In VoteService.cs
        public async Task<VoteResponseDTO> VoteAnswerAsync(int answerId, string voteType, int userId)
        {
            // Validate vote type
            if (voteType != "up" && voteType != "down" && voteType != "remove")
            {
                throw new ArgumentException("Vote type must be 'up', 'down', or 'remove'");
            }

            // Check if answer exists
            var answer = await _answerRepository.GetByIdAsync(answerId);
            if (answer == null)
            {
                throw new KeyNotFoundException($"Answer with ID {answerId} not found.");
            }

            // Prevent voting on own answer
            if (answer.UserId == userId)
            {
                throw new InvalidOperationException("Cannot vote on your own answer.");
            }

            // Check if user already voted
            var existingVote = await _voteRepository.GetVoteByUserAndAnswerAsync(userId, answerId);

            VoteDTO userVote = null;
            int upvotes = 0;
            int downvotes = 0;

            if (existingVote != null)
            {
                // If same vote type, remove the vote (toggle off)
                if (existingVote.VoteType == voteType || voteType == "remove")
                {
                    await _voteRepository.DeleteAsync(existingVote);
                    // userVote remains null
                }
                else
                {
                    // Change vote type
                    existingVote.VoteType = voteType;
                    existingVote.CreatedAt = DateTime.UtcNow;
                    await _voteRepository.UpdateAsync(existingVote);
                    userVote = _mapper.Map<VoteDTO>(existingVote);
                }
            }
            else
            {
                // If voteType is 'remove', there's nothing to remove
                if (voteType != "remove")
                {
                    // Create new vote
                    var newVote = new Vote
                    {
                        AnswerId = answerId,
                        UserId = userId,
                        VoteType = voteType,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _voteRepository.AddAsync(newVote);
                    userVote = _mapper.Map<VoteDTO>(newVote);
                }
            }

            // Get updated vote counts
            upvotes = await _voteRepository.GetVoteCountAsync(answerId, "up");
            downvotes = await _voteRepository.GetVoteCountAsync(answerId, "down");

            return new VoteResponseDTO
            {
                Upvotes = upvotes,
                Downvotes = downvotes,
                UserVote = userVote
            };
        }
    }
}