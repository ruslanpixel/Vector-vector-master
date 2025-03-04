using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EconomicInformation
{
    public interface IProjectEconomicInfoService
    {
        Task AddProject(Guid projectId, decimal totalCostOfContractWithoutVac);
        Task ChangeTotalCostOfContractWithoutVac(Guid projectId, decimal totalCostOfContractWithoutVac);
        Task AddStageToProject(Guid projectId, Guid stageId, decimal workingGroupCosts, decimal travelExpenses, decimal cost);
        Task DeleteStageFromProject(Guid projectId, Guid stageId);
        Task OnStageChangeWorkingGroupCosts(Guid projectId, Guid stageId, decimal workingGroupCosts);
        Task OnStageChangeTravelExpenses(Guid projectId, Guid stageId, decimal travelExpenses);
        Task OnStageChangeCost(Guid projectId, Guid stageId, decimal cost);
        Task DeleteExpense(Guid projectId, Guid stageId, Guid expenseId);
        Task CreateExpesne(Guid projectId, Guid stageId, Guid expenseId, decimal amount);
        Task OnExpenseChangeAmount(Guid projectId, Guid stageId, Guid expenseId, decimal amount);
        Task DeleteIncome(Guid projectId, Guid stageId, Guid incomeId);
        Task CreateIncome(Guid projectId, Guid stageId, Guid incomeId, decimal amount);
        Task OnIncomeChangeAmount(Guid projectId, Guid stageId, Guid incomeId, decimal amount);
    }
}
