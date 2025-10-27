using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        private readonly IBaseService _baseService;
        private readonly IUserService _userService;

        public QuestionController(IQuestionService questionService, IBaseService baseService, IUserService userService)
        {
            _questionService = questionService;
            _baseService = baseService;
            _userService = userService;
        }

        [HttpGet("only")]
        [AllowAnonymous]
        public async Task<ActionResult<List<QuestionDTO>>> GetOnlyQuestions()
        {
            return Ok(await _questionService.GetOnlyAllQuestions());
        }

        [HttpGet]
        public async Task<ActionResult<List<QuestionDTO>>> GetQuestions()
        {
            return Ok(await _questionService.GetApprovedQuestions());
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<QuestionDTO>>> GetPendingQuestions()
        {
            var questions = await _questionService.GetPendingQuestions();
            return Ok(questions);
        }

        [HttpPost]
        public async Task<ActionResult<QuestionDTO>> CreateQuestion(QuestionCreateDTO questionCreateDTO)
        {

            var userId = _baseService.GetUserId();
            var question = await _questionService.CreateQuestion(questionCreateDTO, userId);
            return CreatedAtAction(nameof(GetQuestion), new { id = question.Id }, question);

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<QuestionDTO>> UpdateQuestion(int id, QuestionCreateDTO questionCreateDTO)
        {

            var userId = _baseService.GetUserId();
            var userRole = _baseService.GetUserRole();
            var question = await _questionService.UpdateQuestion(id, questionCreateDTO, userId, userRole);
            return Ok(question);
        }


        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            var userId = _baseService.GetUserId();
            var userRole = _baseService.GetUserRole();
            await _questionService.DeleteQuestion(id, userId, userRole);
            return NoContent();
        }

        [HttpPost("{id}/end")]
        public async Task<ActionResult> EndConversation(int id)
        {
            var userId = _baseService.GetUserId();
            var userRole = _baseService.GetUserRole();

            var result = await _userService.EndConversationAsync(id, userId, userRole);

            if (result)
            {
                return Ok(new { message = "Conversation ended successfully" });
            }

            return BadRequest("Failed to end conversation");
        }

        [HttpPut("status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateQuestionStatus(QuestionStatusUpdateDTO statusUpdate)
        {
            if (statusUpdate == null)
            {
                return BadRequest("Status update data is required");
            }

            // If rejecting, require a comment
            if (statusUpdate.Status == "rejected" && string.IsNullOrWhiteSpace(statusUpdate.RejectionComment))
            {
                return BadRequest("Rejection comment is required when rejecting a question.");
            }

            try
            {
                await _questionService.UpdateQuestionStatus(statusUpdate);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

       [HttpGet("{id}")]
        public async Task<ActionResult<QuestionDTO>> GetQuestion(int id)
        {
            try
            {
                int? userId = null;
                if (User.Identity.IsAuthenticated)
                {
                    userId = _baseService.GetUserId();
                }

                var question = await _questionService.GetQuestionWithVotes(id, userId);
                if (question == null)
                {
                    return NotFound();
                }
                return Ok(question);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
