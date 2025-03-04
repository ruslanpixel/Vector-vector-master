using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Net;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Stages
{
    public class SpecialStagesTests : BaseTests
    {
        public SpecialStagesTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void CreateSpecialStage_ParentStageIsNormal_Created()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;

            // Act
            var response = await api.Stages.CreateStage(projectId, specialStageToCreate, stageId);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.Code);
        }

        [Fact]
        public async void CreateSpecialStage_AsRoot_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;

            // Act
            ActStarted();
            var response = await api.Stages.CreateStage(projectId, specialStageToCreate, parentStageId: null);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateNornalStage_ParentIsSpecialStage_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid specialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, stageId).Id();

            // Act
            ActStarted();
            var response = await api.Stages.CreateStage(projectId, parentStageId: specialStageId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void ChangeStageTypeFromNormalToSpecial_HasBrothers_BadRequst()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var testedStage = await api.Stages.CreateStage(projectId, stageId).Value();
            await api.Stages.CreateStage(projectId, stageId);

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            ActStarted();
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void ChangeStageTypeFromNormalToSpecial_HasIncomes_BadRequst()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var testedStage = await api.Stages.CreateStage(projectId, stageId).Value();
            await api.Incomes.CreateIncome(testedStage.Id);

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            ActStarted();
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void ChangeStageTypeFromNormalToSpecial_HasExpenses_BadRequst()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var testedStage = await api.Stages.CreateStage(projectId, stageId).Value();
            await api.Expenses.CreateExpense(testedStage.Id, counterpartyId);

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            ActStarted();
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact(Skip = "Надо замокать сервис minio")]
        public async void ChangeStageTypeFromNormalToSpecial_HasDocuments_BadRequst()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            Guid documentId = await api.Documents.CreateDocument("file", "anycontent").Id();

            var testedStage = await api.Stages.CreateStage(projectId, stageId).Value();
            await api.Stages.AttachDocuments(testedStage.Id, new[] { documentId });

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void ChangeStageTypeFromSpecialToNormal_ParentIsSpecial_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid specialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, stageId).Id();

            var specialSubStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialSubStageToCreate.IsSpecial = true;
            var testedStage = await api.Stages.CreateStage(projectId, specialSubStageToCreate, parentStageId: specialStageId).Value();

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = false;
            ActStarted();
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void ChangeStageTypeFromNormalToSpecial_WithNormalSubStage_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var testedStage = await api.Stages.CreateStage(projectId, stageId).Value();

            Guid subStageId = await api.Stages.CreateStage(projectId, testedStage.Id).Id();

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            ActStarted();
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void ChangeStageTypeFromNormalToSpecial_WithoutAll_NoContentAndTypeChanged()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var testedStage = await api.Stages.CreateStage(projectId, stageId).Value();

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);

            var receivedStage = await api.Stages.GetStageById(testedStage.Id).Value();
            Assert.True(receivedStage.IsSpecial);
        }

        [Fact]
        public async void ChangeStageTypeFromNormalToSpecial_WithSpecialSubStage_NoContentAndTypeChanged()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var testedStage = await api.Stages.CreateStage(projectId, stageId).Value();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid specialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, testedStage.Id).Id();

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);

            var receivedStage = await api.Stages.GetStageById(testedStage.Id).Value();
            Assert.True(receivedStage.IsSpecial);
        }


        [Fact(Skip = "Надо замокать сервис minio")]
        public async void AttachDoucnets_ToSpecialStage_BadRequst()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            Guid documentId = await api.Documents.CreateDocument("file", "anycontent").Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid specialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, stageId).Id();

            // Act
            var response = await api.Stages.AttachDocuments(specialStageId, new[] { documentId });

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }


        [Fact]
        public async void AfterChangeStageTypeFromNormalToSpecial_EconomicDataByItStageCleanned()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var testedStageToCreate = ModelFactory.Create<CreateStageModel>();
            testedStageToCreate.WorkingGroupCosts = 33;
            testedStageToCreate.TravelExpenses = 33;
            testedStageToCreate.Cost = 33;
            var testedStage = await api.Stages.CreateStage(projectId, testedStageToCreate, stageId).Value();

            // Act
            var testedStageToUpdate = testedStage.ToUpdate();
            testedStageToUpdate.IsSpecial = true;
            var response = await api.Stages.UpdateStage(testedStage.Id, testedStageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);

            var receivedStage = await api.Stages.GetStageById(testedStage.Id).Value();
            Assert.Equal(0, receivedStage.WorkingGroupCosts);
            Assert.Equal(0, receivedStage.TravelExpenses);
            Assert.Equal(0, receivedStage.Cost);
        }
    }
}
