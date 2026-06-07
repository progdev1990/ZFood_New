using System;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IWinnerRepository
    {
        Task<Winner> GetActiveCooldownByNationalCodeAsync(string nationalCode, DateTime currentDate);
    }
}
