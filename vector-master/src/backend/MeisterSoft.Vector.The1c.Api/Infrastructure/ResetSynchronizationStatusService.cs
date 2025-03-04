using MeisterSoft.Vector.The1c.Api.Models;
using Serilog;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api
{
    public sealed class ResetSynchronizationStatusService
    {
        private readonly SynchronizationStatusService _synchronizationStatusService;

        public ResetSynchronizationStatusService(SynchronizationStatusService synchronizationStatusService)
        {
            _synchronizationStatusService = synchronizationStatusService;
        }

        public async Task ResetSynchronizationStatus()
        {
            var synchronizationStatus = await _synchronizationStatusService.GetSynchronizationStatus();

            if (synchronizationStatus == The1cSynchronizationStatus.Running)
                Log.Warning("1C synchronization status is 'InProgress' immediately after restart.");

            await _synchronizationStatusService.SetSynchronizationStatus(The1cSynchronizationStatus.NotRunning);
        }
    }
}
