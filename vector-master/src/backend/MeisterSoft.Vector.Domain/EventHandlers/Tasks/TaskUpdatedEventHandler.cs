using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Domain.EventHandlers.Tasks
{
    public class TaskUpdatedEventHandler : IDomainEventHandler<TaskUpdatedEvent>
    {
        private readonly IPlanningReportUpdater _planningReportUpdater;

        public TaskUpdatedEventHandler(IPlanningReportUpdater planningReportUpdater)
        {
            _planningReportUpdater = planningReportUpdater;
        }

        public async Task Handle(TaskUpdatedEvent domainEvent)
        {
            //todo: более тонкое события TaskNameChangedEvent & TaskPeriodChangedEvent
            await _planningReportUpdater.UpdatePlanningReportAsync();
        }
    }
}
