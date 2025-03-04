using MeisterSoft.Vector.The1c.Api.Models;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public sealed class Synchronizer : ISynchronizer
    {
        private readonly The1cSynchronizer _the1CSynchronizer;
        private readonly ClockTimeOfSynchronizationService _clockTimeOfSynchronizationService;
        private readonly ZupSettingsService _zupSettingsService;

        public Synchronizer(The1cSynchronizer the1CSynchronizer,
            ClockTimeOfSynchronizationService clockTimeOfSynchronizationService,
            ZupSettingsService zupSettingsService)
        {
            _the1CSynchronizer = the1CSynchronizer;
            _clockTimeOfSynchronizationService = clockTimeOfSynchronizationService;
            _zupSettingsService = zupSettingsService;
        }

        public async Task SynchronizeAsync(CancellationToken stoppingToken)
        {
            ZupSettingsModel zupSettingsModel = await _zupSettingsService.GetZupSettings();

            if (zupSettingsModel == null)
            {
                Log.Warning("Synchronization skipped, because 1C Zup settings is not set.");
                return;
            }

            await _the1CSynchronizer.Synchronize(zupSettingsModel);
        }

        public async Task<TimeSpan> GetClockTimeOfSynchronization()
        {
            int clockTimeOfSynchronization = await _clockTimeOfSynchronizationService.GetClockTimeOfSynchronization();

            return TimeSpan.FromHours(clockTimeOfSynchronization);
        }
    }
}
