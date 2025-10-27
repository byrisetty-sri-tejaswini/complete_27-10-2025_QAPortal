using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Data;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{
    public class VoteRepository : GenericRepository<Vote>, IVoteRepository
    {
        public VoteRepository(QAPortalDbContext context) : base(context) { }

        public async Task<Vote> GetVoteByUserAndAnswerAsync(int userId, int answerId)
        {
            return await _context.Votes
                .FirstOrDefaultAsync(v => v.UserId == userId && v.AnswerId == answerId);
        }

        public async Task<int> GetVoteCountAsync(int answerId, string voteType)
        {
            return await _context.Votes
                .CountAsync(v => v.AnswerId == answerId && v.VoteType == voteType);
        }

        public async Task<bool> UserHasVotedAsync(int userId, int answerId)
        {
            return await _context.Votes
                .AnyAsync(v => v.UserId == userId && v.AnswerId == answerId);
        }    
    }
}