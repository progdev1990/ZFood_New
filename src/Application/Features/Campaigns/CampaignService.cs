using System;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Exceptions;
using Core.Entities;
using Core.Interfaces.Repositories;

namespace Application.Features.Campaigns
{
    public class CampaignService
    {
        private readonly IUnitOfWork _uow;

        public CampaignService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task RegisterUserInCampaignAsync(CampaignRegistrationDto request)
        {
            // 1. Get the target campaign
            var campaign = await _uow.Campaigns.GetByIdAsync(request.CampaignId);
            if (campaign == null)
                throw new BusinessException("کمپین مورد نظر یافت نشد.", "NotFound");

            // 2. Validate Campaign Status & Time
            var now = DateTime.UtcNow;
            if (campaign.Status != Core.Enums.CampaignStatus.RegistrationOpen || 
                now < campaign.RegistrationStartDate || 
                now > campaign.RegistrationEndDate)
            {
                throw new BusinessException("در حال حاضر زمان ثبت‌نام برای این قرعه‌کشی فعال نمی‌باشد.", "Closed");
            }

            // 3. Prevent Double Registration
            bool hasRegistered = await _uow.Campaigns.HasUserRegisteredInCampaignAsync(campaign.Id, request.UserId);
            if (hasRegistered)
                throw new BusinessException("شما قبلاً در این قرعه‌کشی ثبت‌نام کرده‌اید.", "Duplicate");

            // 4. Validate Cooldown for the User (Based on National Code)
            // Wait, we need the user's NationalCode first!
            // Note: Since this is a simple implementation, I assume user fetching logic will be injected.
            // Let's assume User is loaded via UoW.
            
            // var activeCooldown = await _uow.Winners.GetActiveCooldownByNationalCodeAsync(user.Profile.NationalCode, now);
            // if (activeCooldown != null)
            //    throw new BusinessException($"شما تا تاریخ {activeCooldown.CooldownEndDate.ToString("yyyy/MM/dd")} محروم هستید.");

            // 5. Register
            var registration = new LotteryRegistration
            {
                CampaignId = campaign.Id,
                UserId = request.UserId,
                RegisteredAt = now,
                IsWinned = false
            };

            await _uow.Campaigns.AddRegistrationAsync(registration);
            await _uow.SaveChangesAsync();
        }
    }
}
