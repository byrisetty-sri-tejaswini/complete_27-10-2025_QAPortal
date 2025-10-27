using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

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
            Console.WriteLine("login hitting..");
            var response = await _authService.Login(userLoginDTO.Username, userLoginDTO.Password);
            return Ok(response);
        }

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            // Initiate Google OAuth challenge
            var props = new AuthenticationProperties
            {
                RedirectUri = "/api/auth/google-callback"
            };
            return Challenge(props, "Google");
        }

        [HttpGet("google-callback")]
        public async Task<IActionResult> GoogleCallback()
        {
            var result = await HttpContext.AuthenticateAsync("ExternalCookie");
            if (!result.Succeeded || result.Principal == null)
            {
                return Redirect("http://localhost:3000/login?error=google_auth_failed");
            }

            var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                return Redirect("http://localhost:3000/login?error=email_missing");
            }

            var existingUser = await _authService.GetUserByEmailAsync(email);
            if (existingUser == null)
            {
                var userCreateDto = new UserCreateDTO
                {
                    Username = email.Split('@')[0], // or use full email
                    Email = email,
                };
                existingUser = await _authService.RegisterExternal(userCreateDto);
            }

            var token = _authService.CreateTokenForUser(existingUser.Id);
            var role = existingUser.Role.ToString();
            Console.WriteLine("Generated Token: " + token);

            // Redirect to frontend with token
            return Redirect($"http://localhost:3000/auth/callback?token={Uri.EscapeDataString(token)}&role={Uri.EscapeDataString(role)}");
        }
    }
}