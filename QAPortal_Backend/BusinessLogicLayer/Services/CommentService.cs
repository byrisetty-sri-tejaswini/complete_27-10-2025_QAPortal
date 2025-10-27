using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IAnswerRepository _answerRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBaseService _baseService;
        private readonly IMapper _mapper;

        public CommentService(
            ICommentRepository commentRepository,
            IAnswerRepository answerRepository,
            IUserRepository userRepository,
            IBaseService baseService,
            IMapper mapper)
        {
            _commentRepository = commentRepository;
            _answerRepository = answerRepository;
            _userRepository = userRepository;
            _baseService = baseService;
            _mapper = mapper;
        }

        public async Task<List<CommentDTO>> GetCommentsByAnswerIdAsync(int answerId)
        {
            var commentsQuery = _commentRepository.GetCommentsByAnswerId(answerId);
            var comments = await commentsQuery.ToListAsync();

            var commentDTOs = _mapper.Map<List<CommentDTO>>(comments);

            // For each top-level comment, get its replies
            foreach (var commentDTO in commentDTOs)
            {
                var repliesQuery = _commentRepository.GetRepliesByCommentId(commentDTO.Id);
                var replies = await repliesQuery.ToListAsync();
                commentDTO.Replies = _mapper.Map<List<CommentDTO>>(replies);
            }

            return commentDTOs;
        }

        public async Task<CommentDTO> CreateCommentAsync(CreateCommentDTO createCommentDTO, int userId)
        {
            // Verify the answer exists
            var answer = await _answerRepository.GetByIdAsync(createCommentDTO.AnswerId);
            if (answer == null)
            {
                throw new KeyNotFoundException("Answer not found");
            }

            // If it's a reply to another comment, verify that comment exists
            if (createCommentDTO.ParentCommentId.HasValue)
            {
                var parentComment = await _commentRepository.GetByIdAsync(createCommentDTO.ParentCommentId.Value);
                if (parentComment == null)
                {
                    throw new KeyNotFoundException("Parent comment not found");
                }
            }

            var comment = new Comment
            {
                Content = createCommentDTO.Content,
                AnswerId = createCommentDTO.AnswerId,
                UserId = userId,
                ParentCommentId = createCommentDTO.ParentCommentId,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveAsync();

            // Get the user for the comment
            var user = await _userRepository.GetByIdAsync(userId);
            var commentDTO = _mapper.Map<CommentDTO>(comment);
            commentDTO.Username = user.Username;

            return commentDTO;
        }

        public async Task<bool> DeleteCommentAsync(int commentId, int userId, string userRole)
        {
            var commentQuery = _commentRepository.GetCommentWithDetails();
            var comment = await commentQuery.FirstOrDefaultAsync(c => c.Id == commentId);
            
            if (comment == null)
            {
                throw new KeyNotFoundException("Comment not found");
            }

            // Check if the user is the owner of the comment or an admin
            if (comment.UserId != userId && userRole != "Admin")
            {
                throw new UnauthorizedAccessException("You can only delete your own comments or as an admin");
            }

            // If this is a parent comment, also delete all its replies
            if (comment.ParentCommentId == null)
            {
                var repliesQuery = _commentRepository.GetRepliesByCommentId(commentId);
                var replies = await repliesQuery.ToListAsync();
                
                foreach (var reply in replies)
                {
                    await _commentRepository.DeleteAsync(reply);
                }
            }

            await _commentRepository.DeleteAsync(comment);
            await _commentRepository.SaveAsync();
            
            return true;
        }

        public async Task<CommentDTO> UpdateCommentAsync(int commentId, string content, int userId, string userRole)
        {
            var commentQuery = _commentRepository.GetCommentWithDetails();
            var comment = await commentQuery.FirstOrDefaultAsync(c => c.Id == commentId);
            
            if (comment == null)
            {
                throw new KeyNotFoundException("Comment not found");
            }

            // Check if the user is the owner of the comment or an admin
            if (comment.UserId != userId && userRole != "Admin")
            {
                throw new UnauthorizedAccessException("You can only update your own comments or as an admin");
            }

            comment.Content = content;
            comment.CreatedAt = DateTime.UtcNow; // Update the timestamp

            await _commentRepository.UpdateAsync(comment);
            await _commentRepository.SaveAsync();

            var commentDTO = _mapper.Map<CommentDTO>(comment);
            commentDTO.Username = comment.User.Username;

            return commentDTO;
        }
    }
}