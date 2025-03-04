using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using MeisterSoft.Vector.The1c.Api.Models;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public sealed class SynchronizationStatusService
    {
        private static readonly string key = EnvironmentParameterName.SynchronizationStatus;

        private readonly ISettingsService _settingsService;

        public SynchronizationStatusService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task<The1cSynchronizationStatus> GetSynchronizationStatus()
        {
            var value = await _settingsService.GetSetting(key);

            if (Enum.TryParse(value, out The1cSynchronizationStatus the1cSynchronizationStatus))
                return the1cSynchronizationStatus;

            return The1cSynchronizationStatus.NotRunning;
        }

        public async Task SetSynchronizationStatus(The1cSynchronizationStatus synchronizationStatus)
        {
            var value = synchronizationStatus.ToString();
            await _settingsService.SetSetting(key, value);
        }
    }
}
