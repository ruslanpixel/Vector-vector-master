using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Domain.Infrastructure;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Stages
{
    public sealed class TravelExpensesChangedEventHandler : IDomainEventHandler<TravelExpensesChangedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public TravelExpensesChangedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(TravelExpensesChangedEvent domainEvent)
        {
            await _projectEconomicInfoService.OnStageChangeTravelExpenses(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                travelExpenses: domainEvent.TravelExpenses);
        }
    }
}
