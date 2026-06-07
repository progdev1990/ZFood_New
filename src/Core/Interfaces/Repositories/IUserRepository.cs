using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByMobileAsync(string mobile);
        Task<User> GetByNationalCodeAsync(string nationalCode);
        Task AddAsync(User user);
        void Update(User user);
    }
}
