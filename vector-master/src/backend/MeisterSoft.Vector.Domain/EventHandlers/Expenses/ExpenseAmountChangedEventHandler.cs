using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Expenses;
using MeisterSoft.Vector.Domain.Infrastructure;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Expenses
{
    public sealed class ExpenseAmountChangedEventHandler : IDomainEventHandler<ExpenseAmountChangedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public ExpenseAmountChangedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(ExpenseAmountChangedEvent domainEvent)
        {
            await _projectEconomicInfoService.OnExpenseChangeAmount(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                expenseId: domainEvent.ExpenseId,
                amount: domainEvent.Amount);
        }
    }
}
