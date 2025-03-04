using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Domain.Infrastructure;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Stages
{
    public sealed class NormalStageCreatedEventHandler : IDomainEventHandler<NormalStageCreatedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public NormalStageCreatedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(NormalStageCreatedEvent domainEvent)
        {
            await _projectEconomicInfoService.AddStageToProject(
                domainEvent.ProjectId,
                domainEvent.StageId,
                domainEvent.WorkingGroupCosts,
                domainEvent.TravelExpenses,
                domainEvent.Cost);
        }
    }
}
