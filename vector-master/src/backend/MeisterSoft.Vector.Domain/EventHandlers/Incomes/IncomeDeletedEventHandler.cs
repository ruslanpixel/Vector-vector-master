using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Incomes;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Incomes
{
    public sealed class IncomeDeletedEventHandler : IDomainEventHandler<IncomeDeletedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public IncomeDeletedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(IncomeDeletedEvent domainEvent)
        {
            await _projectEconomicInfoService.DeleteIncome(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                incomeId: domainEvent.IncomeId);
        }
    }
}
