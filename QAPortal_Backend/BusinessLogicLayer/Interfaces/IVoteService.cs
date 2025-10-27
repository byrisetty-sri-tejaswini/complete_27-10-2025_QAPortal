// QAPortal_Backend.BusinessLogicLayer.Interfaces/IVoteService.cs
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces
{
    public interface IVoteService
    {
        // Task<VoteDTO> VoteAnswerAsync(int answerId, string voteType, int userId);
        Task<VoteResponseDTO> VoteAnswerAsync(int answerId, string voteType, int userId);
        Task<int> GetUpvoteCountAsync(int answerId);
        Task<int> GetDownvoteCountAsync(int answerId);
        Task<VoteDTO> GetUserVoteAsync(int userId, int answerId);
        
    }
}