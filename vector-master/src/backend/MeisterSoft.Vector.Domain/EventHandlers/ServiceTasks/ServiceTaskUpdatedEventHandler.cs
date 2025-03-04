using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.ServiceTasks;
using MeisterSoft.Vector.Domain.Services;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.ServiceTasks
{
    public class ServiceTaskUpdatedEventHandler : IDomainEventHandler<ServiceTaskUpdatedEvent>
    {
        private readonly IPlanningReportUpdater _planningReportUpdater;

        public ServiceTaskUpdatedEventHandler(IPlanningReportUpdater planningReportUpdater)
        {
            _planningReportUpdater = planningReportUpdater;
        }

        public async Task Handle(ServiceTaskUpdatedEvent domainEvent)
        {
            //todo: передалать на ShortNameChangedEvent 
            await _planningReportUpdater.UpdatePlanningReportAsync();
        }
    }
}
