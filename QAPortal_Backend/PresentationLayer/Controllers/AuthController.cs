using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Register(UserCreateDTO userCreateDTO)
        {
                var user = await _authService.Register(userCreateDTO, false);
                return CreatedAtAction(nameof(Register), user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<ResponseDto>> Login(UserLoginDTO userLoginDTO)
        {
                var response = await _authService.Login(userLoginDTO.Username, userLoginDTO.Password);
                return Ok(response);
        }
    }
}