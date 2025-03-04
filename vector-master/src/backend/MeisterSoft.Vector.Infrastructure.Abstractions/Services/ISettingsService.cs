using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Abstractions.Services
{
    public interface ISettingsService
    {
        Task SetSetting(string key, string value);
        Task<string> GetSetting(string key);
    }
}
