using System.Threading.Tasks;
using Application.DTOs;
using Application.Exceptions;
using Application.Features.Campaigns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Linq;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Zaer")]
    public class CompleteRegistrationController : ControllerBase
    {
        private readonly CompleteRegistrationService _completeService;

        public CompleteRegistrationController(CompleteRegistrationService completeService)
        {
            _completeService = completeService;
        }

        [HttpPost]
        public async Task<IActionResult> Complete([FromBody] CompleteProfileRequestDto request)
        {
            try
            {
                var userIdStr = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out int userId))
                    return Unauthorized(new { message = "شناسه کاربری نامعتبر است." });

                await _completeService.CompleteRegistrationAsync(userId, request);
                
                return Ok(new { message = "ثبت‌نام شما با همراهان با موفقیت نهایی شد." });
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { code = ex.ErrorCode, message = ex.Message });
            }
            catch (System.Exception)
            {
                return StatusCode(500, new { message = "خطای سرور رخ داد." });
            }
        }
    }
}
