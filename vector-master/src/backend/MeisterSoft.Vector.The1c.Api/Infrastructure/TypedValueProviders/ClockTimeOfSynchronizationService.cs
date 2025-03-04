using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public class ClockTimeOfSynchronizationService
    {
        private const int defaultClockTimeOfSynchronization = 0;

        private static readonly string key = EnvironmentParameterName.ClockTimeOfSynchronization;

        private readonly ISettingsService _settingsService;

        public ClockTimeOfSynchronizationService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task<int> GetClockTimeOfSynchronization()
        {
            var value = await _settingsService.GetSetting(key);

            if (int.TryParse(value, out int clockTimeOfSynchronization))
                return clockTimeOfSynchronization;

            return defaultClockTimeOfSynchronization;
        }

        public async Task SetClockTimeOfSynchronization(int clockTimeOfSynchronization)
        {
            var value = clockTimeOfSynchronization.ToString();
            await _settingsService.SetSetting(key, value);
        }
    }
}
