using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public class DailySynchronizationHostedService<TSynchronizer> : BackgroundService where TSynchronizer : ISynchronizer
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public DailySynchronizationHostedService(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected sealed override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            do
            {
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var synchronizer = scope.ServiceProvider.GetRequiredService<TSynchronizer>();

                    await StartSync(synchronizer, stoppingToken);
                    await WaitTimeOfNextSynchronizationAsync(synchronizer, stoppingToken);
                }
            }
            while (!stoppingToken.IsCancellationRequested);
        }

        private async Task WaitTimeOfNextSynchronizationAsync(TSynchronizer synchronizer, CancellationToken stoppingToken)
        {
            TimeSpan timeToZero = TimeSpan.FromDays(1) - DateTimeOffset.UtcNow.TimeOfDay;
            TimeSpan timeToNextSync = timeToZero + await synchronizer.GetClockTimeOfSynchronization();

            Log.Information($"Time left to next synchronization: {timeToNextSync}");

            await Task.Delay(timeToNextSync, stoppingToken);
        }

        private async Task StartSync(TSynchronizer synchronizer, CancellationToken stoppingToken)
        {
            DateTimeOffset started = DateTime.UtcNow;
            Log.Information($"Synchronization started.");

            try
            {
                await synchronizer.SynchronizeAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Syncronization Error!");
            }

            Log.Information($"Synchronization finished.");
            DateTimeOffset finished = DateTime.UtcNow;

            TimeSpan duration = finished - started;
            Log.Information($"Duration of synchronization: {duration}");
        }
    }
}
