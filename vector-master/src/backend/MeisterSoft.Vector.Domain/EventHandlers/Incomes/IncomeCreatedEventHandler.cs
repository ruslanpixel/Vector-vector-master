using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Incomes;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Incomes
{
    public sealed class IncomeCreatedEventHandler : IDomainEventHandler<IncomeCreatedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public IncomeCreatedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(IncomeCreatedEvent domainEvent)
        {
            await _projectEconomicInfoService.CreateIncome(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                incomeId: domainEvent.IncomeId,
                amount: domainEvent.Amount);
        }
    }
}
