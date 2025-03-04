using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Domain.EventHandlers
{
    public class PlannedTimeSetEventHandler : IDomainEventHandler<PlannedTimeSetEvent>
    {
        private readonly IPlanningReportUpdater _planningReportUpdater;

        public PlannedTimeSetEventHandler(IPlanningReportUpdater planningReportUpdater)
        {
            _planningReportUpdater = planningReportUpdater;
        }

        public async Task Handle(PlannedTimeSetEvent domainEvent)
        {
            await _planningReportUpdater.UpdatePlanningReportAsync();
        }
    }
}
