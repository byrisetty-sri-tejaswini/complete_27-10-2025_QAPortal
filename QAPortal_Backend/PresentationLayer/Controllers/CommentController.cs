// In PresentationLayer/Controllers/CommentController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;
using System.Threading.Tasks;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly IBaseService _baseService;

        public CommentController(ICommentService commentService, IBaseService baseService)
        {
            _commentService = commentService;
            _baseService = baseService;
        }

        [HttpGet("answer/{answerId}")]
        public async Task<ActionResult<List<CommentDTO>>> GetCommentsByAnswerId(int answerId)
        {
            var comments = await _commentService.GetCommentsByAnswerIdAsync(answerId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<ActionResult<CommentDTO>> CreateComment([FromBody] CreateCommentDTO createCommentDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = _baseService.GetUserId();
                var comment = await _commentService.CreateCommentAsync(createCommentDTO, userId);
                return Ok(comment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var userRole = _baseService.GetUserRole();
                var result = await _commentService.DeleteCommentAsync(commentId, userId, userRole);
                return Ok(new { success = result });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}