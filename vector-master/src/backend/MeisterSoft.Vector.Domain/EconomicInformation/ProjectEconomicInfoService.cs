using MeisterSoft.Vector.Domain.EconomicInformation.Models;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.EconomicInformation
{
    public class ProjectEconomicInfoService : IProjectEconomicInfoService
    {
        private readonly IProjectEconomicInfoStorage _projectEconomicInfoStorage;
        private readonly IProjectEconomicInfoNotifyService _projectEconomicInfoNotifyService;

        public ProjectEconomicInfoService(
            IProjectEconomicInfoStorage projectEconomicInfoStorage,
            IProjectEconomicInfoNotifyService projectEconomicInfoNotifyService)
        {
            _projectEconomicInfoStorage = projectEconomicInfoStorage;
            _projectEconomicInfoNotifyService = projectEconomicInfoNotifyService;
        }

        //---Project---------------------------------------------------------------------------------------------------

        public async Task AddProject(Guid projectId, decimal totalCostOfContractWithoutVac)
        {
            ProjectEconomicInfoModel project = new ProjectEconomicInfoModel()
            {
                ProjectId = projectId,
                TotalCostOfContractWithoutVac = totalCostOfContractWithoutVac
            };

            await _projectEconomicInfoStorage.SaveProject(project);

            await Task.CompletedTask;
        }

        public async Task ChangeTotalCostOfContractWithoutVac(Guid projectId, decimal totalCostOfContractWithoutVac)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            project.TotalCostOfContractWithoutVac = totalCostOfContractWithoutVac;

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
        }

        //---Stages----------------------------------------------------------------------------------------------------

        public async Task AddStageToProject(
            Guid projectId,
            Guid stageId,
            decimal workingGroupCosts,
            decimal travelExpenses,
            decimal cost)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = new StageEconomicInfoModel
            {
                StageId = stageId,
                WorkingGroupCosts = workingGroupCosts,
                TravelExpenses = travelExpenses,
                Cost = cost
            };
            project.Stages.Add(stage);

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
        }

        public async Task DeleteStageFromProject(Guid projectId, Guid stageId)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            project.Stages.Remove(stage);

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
        }

        public async Task OnStageChangeWorkingGroupCosts(Guid projectId, Guid stageId, decimal workingGroupCosts)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            stage.WorkingGroupCosts = workingGroupCosts;

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        public async Task OnStageChangeTravelExpenses(Guid projectId, Guid stageId, decimal travelExpenses)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            stage.TravelExpenses = travelExpenses;

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        public async Task OnStageChangeCost(Guid projectId, Guid stageId, decimal cost)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            stage.Cost = cost;

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        //---Incomes---------------------------------------------------------------------------------------------------

        public async Task CreateIncome(Guid projectId, Guid stageId, Guid incomeId, decimal amount)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var income = new IncomeEconomicInfoModel
            {
                IncomeId = incomeId,
                Amount = amount
            };

            stage.Incomes.Add(income);

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        public async Task DeleteIncome(Guid projectId, Guid stageId, Guid incomeId)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var income = stage.Incomes.FirstOrDefault(s => s.IncomeId == incomeId);

            if (income == null)
            {
                Log.Warning($"Income with id='{incomeId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            stage.Incomes.Remove(income);

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        public async Task OnIncomeChangeAmount(Guid projectId, Guid stageId, Guid incomeId, decimal amount)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var income = stage.Incomes.FirstOrDefault(s => s.IncomeId == incomeId);

            if (income == null)
            {
                Log.Warning($"Stage with id='{incomeId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            income.Amount = amount;

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        //---Expenses--------------------------------------------------------------------------------------------------

        public async Task CreateExpesne(Guid projectId, Guid stageId, Guid expenseId, decimal amount)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var expense = new ExpenseEconomicInfoModel
            {
                ExpenseId = expenseId,
                Amount = amount
            };

            stage.Expenses.Add(expense);

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        public async Task DeleteExpense(Guid projectId, Guid stageId, Guid expenseId)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var expense = stage.Expenses.FirstOrDefault(s => s.ExpenseId == expenseId);

            if (expense == null)
            {
                Log.Warning($"Expense with id='{expenseId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            stage.Expenses.Remove(expense);

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }

        public async Task OnExpenseChangeAmount(Guid projectId, Guid stageId, Guid expenseId, decimal amount)
        {
            ProjectEconomicInfoModel project = await _projectEconomicInfoStorage.GetProject(projectId);

            if (project == null)
            {
                Log.Warning($"Project with id='{projectId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var stage = project.Stages.FirstOrDefault(s => s.StageId == stageId);

            if (stage == null)
            {
                Log.Warning($"Stage with id='{stageId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            var expense = stage.Expenses.FirstOrDefault(s => s.ExpenseId == expenseId);

            if (expense == null)
            {
                Log.Warning($"Expense with id='{expenseId}' not found in {nameof(IProjectEconomicInfoStorage)}");
                return;
            }

            expense.Amount = amount;

            await _projectEconomicInfoStorage.SaveProject(project);

            await _projectEconomicInfoNotifyService.ProjectChanged(project);
            await _projectEconomicInfoNotifyService.StageChanged(stage);
        }
    }
}
