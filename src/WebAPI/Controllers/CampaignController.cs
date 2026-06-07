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
    public class CampaignController : ControllerBase
    {
        private readonly CampaignService _campaignService;

        public CampaignController(CampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterInCampaign([FromBody] int campaignId)
        {
            try
            {
                var userIdStr = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out int userId))
                    return Unauthorized("شناسه کاربری نامعتبر است.");

                var dto = new CampaignRegistrationDto
                {
                    UserId = userId,
                    CampaignId = campaignId
                };

                await _campaignService.RegisterUserInCampaignAsync(dto);
                return Ok(new { message = "ثبت‌نام شما در قرعه‌کشی با موفقیت انجام شد." });
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { code = ex.ErrorCode, message = ex.Message });
            }
        }
    }
}
