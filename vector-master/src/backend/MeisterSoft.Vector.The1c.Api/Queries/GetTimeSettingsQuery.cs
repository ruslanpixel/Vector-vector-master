using System.Threading.Tasks;
using MeisterSoft.Vector.The1c.Api.Models;

namespace MeisterSoft.Vector.The1c.Api.Queries
{
    public sealed class GetTimeSettingsQuery
    {
        private readonly ClockTimeOfSynchronizationService _clockTimeOfSynchronizationService;

        public GetTimeSettingsQuery(ClockTimeOfSynchronizationService clockTimeOfSynchronizationService)
        {
            _clockTimeOfSynchronizationService = clockTimeOfSynchronizationService;
        }

        public async Task<TimeSettingsModel> ExecuteAsync()
        {
            int clockTimeOfSynchronization = await _clockTimeOfSynchronizationService.GetClockTimeOfSynchronization();

            return new TimeSettingsModel
            {
                ClockTimeOfSynchronization = clockTimeOfSynchronization
            };
        }
    }
}
