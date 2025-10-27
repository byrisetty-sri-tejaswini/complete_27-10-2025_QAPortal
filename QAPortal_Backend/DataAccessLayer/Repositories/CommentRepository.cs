using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Data;
using System.Linq.Expressions;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        public CommentRepository(QAPortalDbContext context) : base(context) { }

        public IQueryable<Comment> GetCommentsByAnswerId(int answerId)
        {
            return _context.Comments
                .Include(c => c.User)
                .Include(c => c.Replies)
                .Where(c => c.AnswerId == answerId && c.ParentCommentId == null);
        }

        public IQueryable<Comment> GetRepliesByCommentId(int commentId)
        {
            return _context.Comments
                .Include(c => c.User)
                .Where(c => c.ParentCommentId == commentId);
        }

        public IQueryable<Comment> GetCommentWithDetails()
        {
            return _context.Comments
                .Include(c => c.User)
                .Include(c => c.ParentComment)
                .Include(c => c.Answer);
        }

        public async Task<bool> UserOwnsCommentAsync(int commentId, int userId)
        {
            return await _context.Comments
                .AnyAsync(c => c.Id == commentId && c.UserId == userId);
        }
    }
}