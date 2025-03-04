using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Stages;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Stages
{
    public sealed class CostChangedEventHandler : IDomainEventHandler<CostChangedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public CostChangedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(CostChangedEvent domainEvent)
        {
            await _projectEconomicInfoService.OnStageChangeCost(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                cost: domainEvent.Cost);
        }
    }
}
