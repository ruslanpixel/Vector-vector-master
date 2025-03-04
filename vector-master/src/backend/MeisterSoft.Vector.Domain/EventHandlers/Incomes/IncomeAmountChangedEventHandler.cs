using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Incomes;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Incomes
{
    public sealed class IncomeAmountChangedEventHandler : IDomainEventHandler<IncomeAmountChangedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public IncomeAmountChangedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(IncomeAmountChangedEvent domainEvent)
        {
            await _projectEconomicInfoService.OnIncomeChangeAmount(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                incomeId: domainEvent.IncomeId,
                amount: domainEvent.Amount);
        }
    }
}
