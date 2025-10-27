using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces;

public interface ICommentService
{
    Task<List<CommentDTO>> GetCommentsByAnswerIdAsync(int answerId);
    Task<CommentDTO> CreateCommentAsync(CreateCommentDTO createCommentDTO, int userId);
    Task<bool> DeleteCommentAsync(int commentId, int userId, string userRole);
    Task<CommentDTO> UpdateCommentAsync(int commentId, string content, int userId, string userRole);
}