using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.Events.Expenses;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EventHandlers.Expenses
{
    public sealed class ExpenseCreatedEventHandler : IDomainEventHandler<ExpenseCreatedEvent>
    {
        private readonly IProjectEconomicInfoService _projectEconomicInfoService;

        public ExpenseCreatedEventHandler(IProjectEconomicInfoService projectEconomicInfoService)
        {
            _projectEconomicInfoService = projectEconomicInfoService;
        }

        public async Task Handle(ExpenseCreatedEvent domainEvent)
        {
            await _projectEconomicInfoService.CreateExpesne(
                projectId: domainEvent.ProjectId,
                stageId: domainEvent.StageId,
                expenseId: domainEvent.ExpenseId,
                amount: domainEvent.Amount);
        }
    }
}
