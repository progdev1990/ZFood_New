using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface ICampaignRepository
    {
        Task<LotteryCampaign> GetActiveCampaignAsync();
        Task<LotteryCampaign> GetByIdAsync(int id);
        Task AddRegistrationAsync(LotteryRegistration registration);
        Task<bool> HasUserRegisteredInCampaignAsync(int campaignId, int userId);
    }
}
