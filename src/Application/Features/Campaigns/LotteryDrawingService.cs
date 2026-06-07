using System;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Core.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Campaigns
{
    public class LotteryDrawingService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LotteryDrawingService> _logger;

        public LotteryDrawingService(AppDbContext context, ILogger<LotteryDrawingService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// این متد توسط Hangfire در زمان مشخص (یا توسط ادمین به صورت دستی) فراخوانی می‌شود
        /// </summary>
        public async Task<CampaignDrawResultDto> ExecuteDrawAsync(int campaignId)
        {
            _logger.LogInformation($"Starting lottery draw for Campaign: {campaignId}");

            // 1. واکشی اطلاعات کمپین و قفل کردن تغییرات (در سیستم‌های بزرگ می‌توان از Transaction/Lock استفاده کرد)
            var campaign = await _context.Campaigns
                .Include(c => c.Registrations)
                .SingleOrDefaultAsync(c => c.Id == campaignId);

            if (campaign == null)
                throw new Exception("Campaign not found.");

            if (campaign.Status == CampaignStatus.Drawn)
                throw new Exception("This campaign has already been drawn.");

            // 2. فیلتر کردن کاربرانی که کدملی ندارند یا پروفایل ناقص دارند
            // چون ممکنه در حین ثبت‌نام، پروفایلشون مشکل پیدا کرده باشه
            var validRegistrations = await _context.Registrations
                .Include(r => r.User)
                .ThenInclude(u => u.Profile)
                .Where(r => r.CampaignId == campaignId && r.User.Profile != null && !string.IsNullOrEmpty(r.User.Profile.NationalCode))
                .ToListAsync();

            int totalValid = validRegistrations.Count;

            // 3. پیدا کردن برنده‌ها با مرتب‌سازی تصادفی (Random Sort)
            // در SQL از ORDER BY NEWID() استفاده می‌کردیم، اینجا در مموری یا دیتابیس می‌توان رندوم کرد.
            // بهینه‌ترین حالت برای رندوم در EF Core 8
            var winnersList = await _context.Registrations
                .Include(r => r.User)
                .ThenInclude(u => u.Profile)
                .Where(r => r.CampaignId == campaignId)
                .OrderBy(r => EF.Functions.Random()) // معادل ORDER BY NEWID()
                .Take(campaign.TotalWinnersCount)
                .ToListAsync();

            // 4. تغییر وضعیت برنده‌ها
            foreach (var reg in winnersList)
            {
                reg.IsWinned = true;
                _context.Registrations.Update(reg);
            }

            // 5. تغییر وضعیت کمپین به "قرعه‌کشی شده"
            campaign.Status = CampaignStatus.Drawn;
            _context.Campaigns.Update(campaign);

            await _context.SaveChangesAsync();

            // 6. ارسال پیامک‌ها (Fire & Forget)
            // در یک سیستم حرفه‌ای، ارسال پیامک را به یک Job Queue مجزا (مثل RabbitMQ یا Hangfire) می‌سپاریم 
            // تا اگر ارتباط با پنل پیامک قطع شد، فرآیند قرعه‌کشی متوقف نشود.
            foreach (var winner in winnersList)
            {
                var mobile = winner.User.Mobile;
                var fullName = $"{winner.User.Profile.FirstName} {winner.User.Profile.LastName}";
                
                // Queue SMS job...
                // BackgroundJob.Enqueue<SmsService>(s => s.SendWinningSmsAsync(mobile, fullName, campaign.Title, campaign.CompletionDeadline));
            }

            _logger.LogInformation($"Draw completed. {winnersList.Count} winners selected out of {totalValid} valid registrations.");

            return new CampaignDrawResultDto
            {
                CampaignId = campaignId,
                TotalRegistrations = totalValid,
                WinnersCount = winnersList.Count,
                IsSuccess = true
            };
        }
    }
}
