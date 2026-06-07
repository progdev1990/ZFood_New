using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByMobileAsync(string mobile)
        {
            return await _context.Users
                .Include(u => u.Profile)
                .SingleOrDefaultAsync(u => u.Mobile == mobile);
        }

        public async Task<User> GetByNationalCodeAsync(string nationalCode)
        {
            return await _context.Users
                .Include(u => u.Profile)
                .SingleOrDefaultAsync(u => u.Profile != null && u.Profile.NationalCode == nationalCode);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
        }
    }
}
