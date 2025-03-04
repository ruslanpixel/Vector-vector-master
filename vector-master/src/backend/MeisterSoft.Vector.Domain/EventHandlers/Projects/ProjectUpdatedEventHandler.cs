using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Projects;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Domain.EventHandlers.Projects
{
    public class ProjectUpdatedEventHandler : IDomainEventHandler<ProjectUpdatedEvent>
    {
        private readonly IPlanningReportUpdater _planningReportUpdater;

        public ProjectUpdatedEventHandler(IPlanningReportUpdater planningReportUpdater)
        {
            _planningReportUpdater = planningReportUpdater;
        }

        public async Task Handle(ProjectUpdatedEvent domainEvent)
        {
            //todo: более тонкое событие ProjectContractNumberChangedEvent
            await _planningReportUpdater.UpdatePlanningReportAsync();
        }
    }
}
