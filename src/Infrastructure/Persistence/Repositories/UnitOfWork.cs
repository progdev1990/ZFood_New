using System.Threading;
using System.Threading.Tasks;
using Core.Interfaces.Repositories;

namespace Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public ICampaignRepository Campaigns { get; }
        public IWinnerRepository Winners { get; }
        public ISystemSettingRepository Settings { get; }

        public UnitOfWork(AppDbContext context, 
                          IUserRepository users, 
                          ICampaignRepository campaigns, 
                          IWinnerRepository winners, 
                          ISystemSettingRepository settings)
        {
            _context = context;
            Users = users;
            Campaigns = campaigns;
            Winners = winners;
            Settings = settings;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
