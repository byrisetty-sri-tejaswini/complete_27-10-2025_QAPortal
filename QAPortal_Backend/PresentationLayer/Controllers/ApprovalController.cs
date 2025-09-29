using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ApprovalController : ControllerBase
    {
        private readonly IApprovalService _approvalService;
        private readonly IBaseService _baseService;

        public ApprovalController(IApprovalService approvalService, IAuthService authService, IBaseService baseService)
        {
            _approvalService = approvalService;
            _baseService = baseService;
        }

        [HttpPost("request-admin")]
        public async Task<IActionResult> RequestAdminApproval()
        {
            var userId = _baseService.GetUserId();
            var userDto = await _approvalService.RequestAdminApproval(userId);
            return Ok(userDto);
        }


        [HttpPost("approve-admin/{approvalId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveAdminRequest([FromRoute] int approvalId)
        {

            var approvedByUserId = _baseService.GetUserId();
            var userDto = await _approvalService.ApproveAdminRequest(approvalId, approvedByUserId);
            return Ok(userDto);
        }

        [HttpGet("pending-role-requests")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingRoleRequests()
        {
            var requests = await _approvalService.GetPendingRoleRequests();
            return Ok(requests);
        }
    }
}