using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Expenses;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Expenses
{
    public sealed class ExpenseDeletedEventHandler : IDomainEventHandler<ExpenseDeletedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public ExpenseDeletedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(ExpenseDeletedEvent domainEvent)
        {
            await _projectEconomicInfoService.DeleteExpense(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                expenseId: domainEvent.ExpenseId);
        }
    }
}
