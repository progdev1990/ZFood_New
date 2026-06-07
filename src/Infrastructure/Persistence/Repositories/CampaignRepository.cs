using System;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class CampaignRepository : ICampaignRepository
    {
        private readonly AppDbContext _context;

        public CampaignRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LotteryCampaign> GetActiveCampaignAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Campaigns
                .Where(c => c.Status == Core.Enums.CampaignStatus.RegistrationOpen &&
                            c.RegistrationStartDate <= now &&
                            c.RegistrationEndDate >= now)
                .OrderBy(c => c.RegistrationEndDate)
                .FirstOrDefaultAsync();
        }

        public async Task<LotteryCampaign> GetByIdAsync(int id)
        {
            return await _context.Campaigns.FindAsync(id);
        }

        public async Task AddRegistrationAsync(LotteryRegistration registration)
        {
            await _context.Registrations.AddAsync(registration);
        }

        public async Task<bool> HasUserRegisteredInCampaignAsync(int campaignId, int userId)
        {
            return await _context.Registrations
                .AnyAsync(r => r.CampaignId == campaignId && r.UserId == userId);
        }
    }
}
