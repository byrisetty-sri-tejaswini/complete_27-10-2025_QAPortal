using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Interfaces
{
    public interface IVoteRepository : IGenericRepository<Vote>
    {
        Task<Vote> GetVoteByUserAndAnswerAsync(int userId, int answerId);
        Task<int> GetVoteCountAsync(int answerId, string voteType);
        Task<bool> UserHasVotedAsync(int userId, int answerId);
    }
}