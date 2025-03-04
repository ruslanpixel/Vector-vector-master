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

namespace MeisterSoft.Vector.IntegrationTests
{
    public class IncomesTests : BaseTests
    {
        public IncomesTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void GetAllIncomes_AfterCreateatedIncomes_CompareIncomes()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId1 = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;
            Guid incomeId2 = (await api.Incomes.CreateIncome(stageId, data.Incomes.income2)).Value.Id;

            var response = await api.Incomes.GetAllIncomes(stageId);

            Assert.True(AllIncomesReceived(response.Value, incomeId1, incomeId2));
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async void CreateIncome_Name_Null_BadRequst()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            data.Incomes.income1.Name = null;

            ActStarted();
            var response = await api.Incomes.CreateIncome(stageId, data.Incomes.income1);

            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Theory]
        [InlineData(255, HttpStatusCode.Created)]
        [InlineData(256, HttpStatusCode.Created)]
        public async void CreateIncome_Name_MaxLength(int length, HttpStatusCode expectedCode)
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            data.Incomes.income1.Name = new string('x', length);

            var response = await api.Incomes.CreateIncome(stageId, data.Incomes.income1);

            Assert.Equal(expectedCode, response.Code);
        }

        [Fact]
        public async void CreateIncome_Name_MaxLength_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            data.Incomes.income1.Name = new string('x', 257);

            ActStarted();
            var response = await api.Incomes.CreateIncome(stageId, data.Incomes.income1);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateIncome_Income_Minus_1_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            data.Incomes.income1.Amount = -1;

            ActStarted();
            var response = await api.Incomes.CreateIncome(stageId, data.Incomes.income1);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void CreateIncome_Income_Minus_2987_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            data.Incomes.income1.Amount = -2987;

            ActStarted();
            var response = await api.Incomes.CreateIncome(stageId, data.Incomes.income1);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void CreateIncome_Normal_Created()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var response = await api.Incomes.CreateIncome(stageId, data.Incomes.income1);

            Assert.Equal(HttpStatusCode.Created, response.Code);
        }

        [Fact]
        public async void GetIncomeById_AfterCreatedIncome_Comapre()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            var response = await api.Incomes.GetIncomeById(incomeId);
            IncomeGetModel createdIncome = response.Value;

            Assert.True(EqualIncomes(data.Incomes.income1, createdIncome));
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async void UpdateIncome_Name_Null_BadRequst()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            data.Incomes.putIncome.Name = null;

            ActStarted();
            var response = await api.Incomes.UpdateIncome(incomeId, data.Incomes.putIncome);

            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Theory]
        [InlineData(255, HttpStatusCode.NoContent)]
        [InlineData(256, HttpStatusCode.NoContent)]
        public async void UpdateIncome_Name_MaxLength(int length, HttpStatusCode expectedCode)
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            data.Incomes.putIncome.Name = new string('x', length);

            var response = await api.Incomes.UpdateIncome(incomeId, data.Incomes.putIncome);

            Assert.Equal(expectedCode, response.Code);
        }

        [Fact]
        public async void UpdateIncome_Name_MaxLength_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            data.Incomes.putIncome.Name = new string('x', 257);

            ActStarted();
            var response = await api.Incomes.UpdateIncome(incomeId, data.Incomes.putIncome);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateIncome_Income_Minus_1_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            data.Incomes.putIncome.Amount = -1;

            ActStarted();
            var response = await api.Incomes.UpdateIncome(incomeId, data.Incomes.putIncome);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void UpdateIncome_Income_Minus_2987_BadRequest()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            data.Incomes.putIncome.Amount = -2987;

            ActStarted();
            var response = await api.Incomes.UpdateIncome(incomeId, data.Incomes.putIncome);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Amount", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void UpdateIncome_Normal_NoContent()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            var response = await api.Incomes.UpdateIncome(incomeId, data.Incomes.putIncome);

            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteIncome_Exists_NoContent()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            var response = await api.Incomes.DeleteIncome(incomeId);

            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteIncome_NonExists_NotFound()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            ActStarted();
            var response = await api.Incomes.DeleteIncome(data.nonexistentGuid);

            Assert.Equal(HttpStatusCode.NotFound, response.Code);
        }

        [Fact]
        public async void DeleteIncome_GetById_NotFound()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            await api.Incomes.DeleteIncome(incomeId);

            ActStarted();
            var response = await api.Incomes.GetIncomeById(incomeId);

            Assert.Equal(HttpStatusCode.NotFound, response.Code);
        }

        [Fact]
        public async void DeleteIncome_GetAll_NotFound()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid incomeId = (await api.Incomes.CreateIncome(stageId, data.Incomes.income1)).Value.Id;

            await api.Incomes.DeleteIncome(incomeId);

            var response = await api.Incomes.GetAllIncomes(stageId);
            IEnumerable<IncomeGetModel> incoms = response.Value;

            Assert.DoesNotContain(incomeId, incoms.Select(i => i.Id));
        }

        [Fact]
        public async void CreateIncome_ToSpecialStage_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid specialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, stageId).Id();

            // Act
            ActStarted();
            var response = await api.Incomes.CreateIncome(specialStageId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        private bool AllIncomesReceived(IEnumerable<IncomeGetModel> allStages, params Guid[] guids)
        {
            return !allStages.Select(p => p.Id).Except(guids).Any();
        }

        private static bool EqualIncomes(IncomePostModel expected, IncomeGetModel actual)
        {
            return expected.Name == actual.Name &&
                    expected.Amount == actual.Amount;
        }
    }
}
