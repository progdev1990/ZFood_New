using System;
using System.Threading;
using System.Threading.Tasks;

namespace Core.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        ICampaignRepository Campaigns { get; }
        IWinnerRepository Winners { get; }
        ISystemSettingRepository Settings { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
