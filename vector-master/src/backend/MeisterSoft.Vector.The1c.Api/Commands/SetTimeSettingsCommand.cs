using System.Threading.Tasks;
using MeisterSoft.Vector.The1c.Api.Models;

namespace MeisterSoft.Vector.The1c.Api.Commands
{
    public sealed class SetTimeSettingsCommand
    {
        private readonly ClockTimeOfSynchronizationService _clockTimeOfSynchronizationService;

        public SetTimeSettingsCommand(ClockTimeOfSynchronizationService clockTimeOfSynchronizationService)
        {
            _clockTimeOfSynchronizationService = clockTimeOfSynchronizationService;
        }

        public async Task ExecuteAsync(TimeSettingsModel timeSettingsModel)
        {
            await _clockTimeOfSynchronizationService.SetClockTimeOfSynchronization(timeSettingsModel.ClockTimeOfSynchronization);
        }
    }
}
