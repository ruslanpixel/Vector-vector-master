using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Stages;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Stages
{
    public sealed class WorkingGroupCostsChangedEventHandler : IDomainEventHandler<WorkingGroupCostsChangedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public WorkingGroupCostsChangedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(WorkingGroupCostsChangedEvent domainEvent)
        {
            await _projectEconomicInfoService.OnStageChangeWorkingGroupCosts(
                projectId: domainEvent.ProjectId, 
                stageId: domainEvent.StageId,
                workingGroupCosts: domainEvent.WorkingGroupCosts);
        }
    }
}
