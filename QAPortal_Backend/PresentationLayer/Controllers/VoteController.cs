// QAPortal_Backend.PresentationLayer.Controllers/VoteController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.PresentationLayer.Controllers;
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VoteController : ControllerBase
    {
        private readonly IVoteService _voteService;
        private readonly IBaseService _baseService;

        public VoteController(IVoteService voteService, IBaseService baseService)
        {
            _voteService = voteService;
            _baseService = baseService;
        }


        [HttpPost("answer/{answerId}")]
        public async Task<ActionResult<VoteResponseDTO>> VoteAnswer(int answerId, [FromBody] VoteRequestDTO request)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var voteResponse = await _voteService.VoteAnswerAsync(answerId, request.VoteType, userId);
                return Ok(voteResponse);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}