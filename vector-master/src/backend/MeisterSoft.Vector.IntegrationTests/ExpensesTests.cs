using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using MeisterSoft.Vector.Application.Models;
using Xunit;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using MeisterSoft.Common.IntegrationTests;
using Xunit.Abstractions;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models.Counterparies;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class ExpensesTests : BaseTests
    {
        public ExpensesTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void GetAllExpenses_AfterCreateatedExpenses_CompareExpenses()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            Guid expenseId1 = await CreateExpense(stageId, counterpartyId);
            Guid expenseId2 = await CreateExpense(stageId, counterpartyId);

            var response = await api.Expenses.GetAllExpenses(stageId);
            IEnumerable<ExpenseGetModel> allExpenses = response.Value;

            Assert.True(AllExpensesReceived(allExpenses, expenseId1, expenseId2));
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async void CreateExpense_Name_Null_BadRequst()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };
            expense.Name = null;

            ActStarted();
            var response = await api.Expenses.CreateExpense(stageId, expense);

            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Theory]
        [InlineData(255, HttpStatusCode.Created)]
        [InlineData(256, HttpStatusCode.Created)]
        public async void CreateExpense_Name_MaxLength(int length, HttpStatusCode expectedCode)
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            expense.Name = new string('x', length);

            var response = await api.Expenses.CreateExpense(stageId, expense);

            Assert.Equal(expectedCode, response.Code);
        }

        [Fact]
        public async void CreateExpense_Name_MaxLength_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            expense.Name = new string('x', 257);

            ActStarted();
            var response = await api.Expenses.CreateExpense(stageId, expense);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateExpense_Expense_Minus_1_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            expense.Amount = -1;

            ActStarted();
            var response = await api.Expenses.CreateExpense(stageId, expense);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void CreateExpense_Expense_Minus_2987_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            expense.Amount = -2987;

            ActStarted();
            var response = await api.Expenses.CreateExpense(stageId, expense);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void CreateExpense_Normal_Created()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            var response = await api.Expenses.CreateExpense(stageId, expense);

            Assert.Equal(HttpStatusCode.Created, response.Code);
        }

        [Fact]
        public async void GetExpenseById_AfterCreatedExpense_Comapre()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            Guid expenseId = await api.Expenses.CreateExpense(stageId, expense).Id();

            var response = await api.Expenses.GetExpenseById(expenseId);
            ExpenseGetModel createdExpense = response.Value;

            Assert.True(EqualExpenses(expense, createdExpense));
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async void UpdateExpense_Name_Null_BadRequst()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            Guid expenseId = await api.Expenses.CreateExpense(stageId, expense).Id();

            var toUpdateExpense = expense.ToUpdate();

            toUpdateExpense.Name = null;

            ActStarted();
            var response = await api.Expenses.UpdateExpense(expenseId, toUpdateExpense);

            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Theory]
        [InlineData(255, HttpStatusCode.NoContent)]
        [InlineData(256, HttpStatusCode.NoContent)]
        public async void UpdateExpense_Name_MaxLength(int length, HttpStatusCode expectedCode)
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            Guid expenseId = await api.Expenses.CreateExpense(stageId, expense).Id();

            var toUpdateExpense = expense.ToUpdate();

            toUpdateExpense.Name = new string('x', length);

            var response = await api.Expenses.UpdateExpense(expenseId, toUpdateExpense);

            Assert.Equal(expectedCode, response.Code);
        }

        [Fact]
        public async void UpdateExpense_Name_MaxLength_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            Guid expenseId = await api.Expenses.CreateExpense(stageId, expense).Id();

            var toUpdateExpense = expense.ToUpdate();

            toUpdateExpense.Name = new string('x', 257);

            ActStarted();
            var response = await api.Expenses.UpdateExpense(expenseId, toUpdateExpense);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateExpense_Expense_Minus_1_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            Guid expenseId = await api.Expenses.CreateExpense(stageId, expense).Id();

            var toUpdateExpense = expense.ToUpdate();
            toUpdateExpense.Amount = -1;

            ActStarted();
            var response = await api.Expenses.UpdateExpense(expenseId, toUpdateExpense);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void UpdateExpense_Expense_Minus_2987_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            Guid expenseId = await api.Expenses.CreateExpense(stageId, expense).Id();

            var toUpdateExpense = expense.ToUpdate();

            toUpdateExpense.Amount = -2987;

            ActStarted();
            var response = await api.Expenses.UpdateExpense(expenseId, toUpdateExpense);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void UpdateExpense_Normal_NoContent()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            data.Expenses.expense1.Counterparty.Id = counterpartyId;

            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            Guid expenseId = await api.Expenses.CreateExpense(stageId, expense).Id();

            var toUpdateExpense = expense.ToUpdate();

            var response = await api.Expenses.UpdateExpense(expenseId, toUpdateExpense);

            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteExpense_Exists_NoContent()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            Guid expenseId = await CreateExpense(stageId, counterpartyId);

            var response = await api.Expenses.DeleteExpense(expenseId);

            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteExpense_NonExists_NotFound()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            ActStarted();
            var response = await api.Expenses.DeleteExpense(data.nonexistentGuid);

            Assert.Equal(HttpStatusCode.NotFound, response.Code);
        }

        [Fact]
        public async void DeleteExpense_GetById_NotFound()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid expenseId = await CreateExpense(stageId, counterpartyId);

            await api.Expenses.DeleteExpense(expenseId);

            ActStarted();
            var response = await api.Expenses.GetExpenseById(expenseId);

            Assert.Equal(HttpStatusCode.NotFound, response.Code);
        }

        [Fact]
        public async void DeleteExpense_GetAll_NotFound()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid expenseId = await CreateExpense(stageId, counterpartyId);

            await api.Expenses.DeleteExpense(expenseId);

            IEnumerable<ExpenseGetModel> allExpenses = (await api.Expenses.GetAllExpenses(stageId)).Value;

            Assert.DoesNotContain(expenseId, allExpenses.Select(i => i.Id));
        }

        [Fact]
        public async void CreateExpense_ToSpecialStage_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid specialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, stageId).Id();

            // Act
            ActStarted();
            var response = await api.Expenses.CreateExpense(specialStageId, counterpartyId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        private async Task<Guid> CreateExpense(Guid stageId, Guid counterpartyId)
        {
            var expense = ModelFactory.Create<ExpensePostModel>();
            expense.Counterparty = new CounterpartyModel { Id = counterpartyId };

            return await api.Expenses.CreateExpense(stageId, expense).Id();
        }

        private bool AllExpensesReceived(IEnumerable<ExpenseGetModel> allStages, params Guid[] guids)
        {
            return !allStages.Select(p => p.Id).Except(guids).Any();
        }

        private static bool EqualExpenses(ExpensePostModel expected, ExpenseGetModel actual)
        {
            return expected.Name == actual.Name &&
                    expected.Amount == actual.Amount;
        }
    }
}
