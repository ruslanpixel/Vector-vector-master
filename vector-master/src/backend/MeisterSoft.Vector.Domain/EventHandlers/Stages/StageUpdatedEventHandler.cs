using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Domain.Events.Stages
{
    public class StageUpdatedEventHandler : IDomainEventHandler<StageUpdatedEvent>
    {
        private readonly IPlanningReportUpdater _planningReportUpdater;

        public StageUpdatedEventHandler(IPlanningReportUpdater planningReportUpdater)
        {
            _planningReportUpdater = planningReportUpdater;
        }

        public async Task Handle(StageUpdatedEvent domainEvent)
        {
            //todo: более тонкое события StageNameChangedEvent
            await _planningReportUpdater.UpdatePlanningReportAsync();
        }
    }
}
