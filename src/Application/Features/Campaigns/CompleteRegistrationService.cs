using System;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Exceptions;
using Core.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Campaigns
{
    public class CompleteRegistrationService
    {
        private readonly AppDbContext _context;

        public CompleteRegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CompleteRegistrationAsync(int userId, CompleteProfileRequestDto request)
        {
            // 1. اعتبارسنجی اولیه: آیا همچین ثبت‌نامی وجود داره؟
            var registration = await _context.Registrations
                .Include(r => r.Campaign)
                .Include(r => r.User)
                .ThenInclude(u => u.Profile)
                .SingleOrDefaultAsync(r => r.Id == request.RegistrationId && r.UserId == userId);

            if (registration == null)
                throw new BusinessException("اطلاعات ثبت‌نام یافت نشد یا متعلق به شما نیست.", "NotFound");

            // 2. آیا اصلا این فرد برنده شده بوده؟
            if (!registration.IsWinned)
                throw new BusinessException("شما در این قرعه‌کشی برنده نشده‌اید.", "NotWinned");

            // 3. آیا مهلت تکمیل ثبت‌نام تموم شده؟
            if (DateTime.UtcNow > registration.Campaign.CompletionDeadline)
                throw new BusinessException("مهلت تکمیل ثبت‌نام برای این قرعه‌کشی به پایان رسیده است.", "DeadlinePassed");

            // 4. آیا قبلاً ثبت‌نامش رو تکمیل کرده بوده (در جدول Winners رکورد داره)؟
            var alreadyCompleted = await _context.Winners.AnyAsync(w => w.RegistrationId == request.RegistrationId);
            if (alreadyCompleted)
                throw new BusinessException("ثبت‌نام شما برای این دوره قبلاً با موفقیت تکمیل شده است.", "AlreadyCompleted");

            // 5. چک کردن محدودیت همراهان (مثلاً ماکزیمم 2 نفر - باید از تنظیمات خوانده شود)
            // برای سادگی اینجا هاردکد 2 را چک می‌کنیم (در واقعیت از SystemSettings خوانده می‌شود)
            var maxCompanionsSetting = await _context.SystemSettings.FindAsync("MaxCompanions");
            int maxCompanions = maxCompanionsSetting != null ? int.Parse(maxCompanionsSetting.Value) : 2;

            if (request.Companions != null && request.Companions.Count > maxCompanions)
                throw new BusinessException($"شما حداکثر مجاز به ثبت {maxCompanions} همراه می‌باشید.", "TooManyCompanions");

            var now = DateTime.UtcNow;

            // 6. خواندن مدت زمان محرومیت از تنظیمات (مثلا 270 روز معادل 9 ماه)
            var cooldownDaysSetting = await _context.SystemSettings.FindAsync("CooldownDays");
            int cooldownDays = cooldownDaysSetting != null ? int.Parse(cooldownDaysSetting.Value) : 270;
            
            // ما تاریخ اعمال محرومیت رو از "تاریخ توزیع غذا" حساب می‌کنیم، نه تاریخ امروز!
            // چون ممکنه غذا هفته آینده توزیع بشه.
            DateTime cooldownEnd = registration.Campaign.FoodDeliveryDate.AddDays(cooldownDays);

            // =======================================================
            // 🚨 چک امنیتی بسیار مهم: Cooldown برای تک تک افراد
            // =======================================================
            
            // الف) چک کردن نفر اصلی
            var mainNationalCode = registration.User.Profile.NationalCode;
            var isMainUserBanned = await _context.Winners
                .AnyAsync(w => w.NationalCode == mainNationalCode && w.CooldownEndDate > now);
                
            if (isMainUserBanned)
                throw new BusinessException("شخص اصلی (شما) در حال حاضر در دوره محرومیت هستید و نمی‌توانید ثبت‌نام را نهایی کنید.");

            // ب) چک کردن تک تک همراهان
            if (request.Companions != null && request.Companions.Any())
            {
                var companionNationalCodes = request.Companions.Select(c => c.NationalCode).ToList();
                
                // آیا کد ملی تکراری تو فرم زده؟
                if (companionNationalCodes.Count != companionNationalCodes.Distinct().Count() || 
                    companionNationalCodes.Contains(mainNationalCode))
                {
                    throw new BusinessException("کد ملی‌های وارد شده تکراری است (خودتان یا همراهان).");
                }

                // چک در دیتابیس
                var bannedCompanions = await _context.Winners
                    .Where(w => companionNationalCodes.Contains(w.NationalCode) && w.CooldownEndDate > now)
                    .Select(w => w.NationalCode)
                    .ToListAsync();

                if (bannedCompanions.Any())
                {
                    throw new BusinessException($"کد ملی {bannedCompanions.First()} در دوره محرومیت قرار دارد و امکان ثبت به عنوان همراه را ندارد.");
                }
            }

            // =======================================================
            // ✅ همه چیز اوکی بود! ذخیره نهایی
            // =======================================================
            
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. ثبت نفر اصلی
                var mainWinner = new Winner
                {
                    CampaignId = registration.CampaignId,
                    RegistrationId = registration.Id,
                    NationalCode = mainNationalCode,
                    FirstName = registration.User.Profile.FirstName,
                    LastName = registration.User.Profile.LastName,
                    IsMainWinner = true,
                    CooldownEndDate = cooldownEnd,
                    IsVoucherDelivered = false,
                    IsFoodDelivered = false
                };
                await _context.Winners.AddAsync(mainWinner);

                // 2. ثبت همراهان
                if (request.Companions != null)
                {
                    foreach (var comp in request.Companions)
                    {
                        var companionWinner = new Winner
                        {
                            CampaignId = registration.CampaignId,
                            RegistrationId = registration.Id,
                            NationalCode = comp.NationalCode,
                            FirstName = comp.FirstName,
                            LastName = comp.LastName,
                            IsMainWinner = false, // همراه است
                            CooldownEndDate = cooldownEnd,
                            IsVoucherDelivered = false,
                            IsFoodDelivered = false
                        };
                        await _context.Winners.AddAsync(companionWinner);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw new BusinessException("خطایی در ثبت اطلاعات رخ داد. لطفاً مجددا تلاش نمایید.", "DatabaseError");
            }
        }
    }
}
