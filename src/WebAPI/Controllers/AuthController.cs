using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Auth;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("sso-login")]
        public async Task<IActionResult> SsoLogin([FromBody] SsoLoginRequestDto request)
        {
            var result = await _authService.ProcessSsoLoginAsync(request.AccessToken);
            
            if (!result.IsSuccess)
                return Unauthorized(new { message = result.Message });

            return Ok(result);
        }
    }
}
