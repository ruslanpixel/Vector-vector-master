using MeisterSoft.Vector.The1c.Api.Models;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.The1c.Api.Queries
{
    public sealed class GetSynchronizationStatusQuery
    {
        private readonly SynchronizationStatusService _the1cSynchronizationStatusService;

        public GetSynchronizationStatusQuery(SynchronizationStatusService the1cSynchronizationStatusService)
        {
            _the1cSynchronizationStatusService = the1cSynchronizationStatusService;
        }

        public async Task<SynchronizationStatusModel> ExecuteAsync()
        {
            var synchronizationStatus = await _the1cSynchronizationStatusService.GetSynchronizationStatus();

            return new SynchronizationStatusModel
            {
                Status = synchronizationStatus
            };
        }
    }
}
