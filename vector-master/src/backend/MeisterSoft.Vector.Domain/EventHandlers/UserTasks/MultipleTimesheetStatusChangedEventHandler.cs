using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.UserTasks;
using MeisterSoft.Vector.Domain.Services;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.UserTasks
{
    public sealed class MultipleTimesheetStatusChangedEventHandler :
        IDomainEventHandler<MultipleTimesheetStatusChangedEvent>
    {
        private readonly IPlanningReportUpdater _planningReportUpdater;

        public MultipleTimesheetStatusChangedEventHandler(IPlanningReportUpdater planningReportUpdater)
        {
            _planningReportUpdater = planningReportUpdater;
        }

        public async Task Handle(MultipleTimesheetStatusChangedEvent domainEvent)
        {
            await _planningReportUpdater.UpdatePlanningReportAsync();
        }
    }
}
