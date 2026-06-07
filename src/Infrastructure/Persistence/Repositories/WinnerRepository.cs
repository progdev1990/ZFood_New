using System;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class WinnerRepository : IWinnerRepository
    {
        private readonly AppDbContext _context;

        public WinnerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Winner> GetActiveCooldownByNationalCodeAsync(string nationalCode, DateTime currentDate)
        {
            // Returns the winner record if the cooldown hasn't expired yet
            return await _context.Winners
                .Where(w => w.NationalCode == nationalCode && w.CooldownEndDate > currentDate)
                .OrderByDescending(w => w.CooldownEndDate)
                .FirstOrDefaultAsync();
        }
    }
}
