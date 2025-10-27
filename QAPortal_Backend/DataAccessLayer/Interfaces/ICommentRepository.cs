using QAPortal_Backend.DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace QAPortal_Backend.DataAccessLayer.Interfaces
{
    public interface ICommentRepository : IGenericRepository<Comment>
    {
        IQueryable<Comment> GetCommentsByAnswerId(int answerId);
        IQueryable<Comment> GetRepliesByCommentId(int commentId);
        IQueryable<Comment> GetCommentWithDetails();
        Task<bool> UserOwnsCommentAsync(int commentId, int userId);
    }
}