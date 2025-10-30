using AuthenticatServer.Models;
using AuthenticatServer.Services;
using Duende.IdentityServer.Extensions;
using AuthenticatServer.Models;
using AuthenticatServer.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AuthenticatServer.Context;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AuthenticatServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello from AuthController");
        }


        [HttpPost("registerInstitution")]
        public async Task<IActionResult> Register([FromForm] RegisterModelInstitution model)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var aspNetUserID=User.FindFirst("uid")?.Value;
            if (model.Password != model.ConfirmPassword)
            {
                return BadRequest(new { message = "Password and confirmation password do not match" });
            }

            var result = await _authService.RegisterAsyncForInstitution(model);

            if (!result.IsAuthenticated)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(result);
        }




        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegisterModelNormalUser model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                return BadRequest(new { message = "Password and confirmation password do not match" });
            }

            var result = await _authService.RegisterAsyncForUser(model);

            if (!result.IsAuthenticated)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Activation")]
        public async Task<Activeme> ActivateAccounte([FromForm] string id)
        {
            Activeme a =new Activeme();
            a.Active = false;
            if (id.IsNullOrEmpty())
            {
                return a;
            }
            a.Active = await _authService.ActivationAccount(id);
        
            return a;
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromForm] string userId)
        {
            

            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { message = "User ID is required" });
            }

            var result = await _authService.LogoutAsync( userId);

            if (!result)
            {
                return BadRequest(new { message = "Logout failed" });
            }

            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var result = await _authService.LoginAsync(model);

            if (!result.IsAuthenticated)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(result);
        }

    }
}
