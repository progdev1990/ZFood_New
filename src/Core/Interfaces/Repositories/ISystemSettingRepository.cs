using System.Threading.Tasks;

namespace Core.Interfaces.Repositories
{
    public interface ISystemSettingRepository
    {
        Task<string> GetValueAsync(string key, string defaultValue = null);
    }
}
