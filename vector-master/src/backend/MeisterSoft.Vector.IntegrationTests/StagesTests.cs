using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class StagesTests : BaseTests
    {
        private Guid projectId;

        public StagesTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            projectId = await api.Projects.CreateProject(counterpartyId).Id();
        }

        [Fact]
        public async void GetStageById_AfterStagesCreated_EqualStage()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            var stage = await api.Stages.CreateStage(projectId, stageToCreate).Value();

            // Act
            var response = await api.Stages.GetStageById(stage.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var returnedStage = response.Value;

            Assert.True(EqualStages(stageToCreate, returnedStage));
        }

        [Fact]
        public async void GetStageById_NonexistentStage_NotFound()
        {
            // Arrange
            Guid nonexistentStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Stages.GetStageById(nonexistentStageId);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.Code);
        }

        [Fact]
        public async void CreateStage_Name_Null_BadRequst()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            stageToCreate.Name = null;

            // Act
            ActStarted();
            var response = await api.Stages.CreateStage(projectId, stageToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Theory]
        [InlineData(255, HttpStatusCode.Created)]
        [InlineData(256, HttpStatusCode.Created)]
        public async void CreateStage_Title_MaxLength(int length, HttpStatusCode expectedCode)
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            stageToCreate.Name = new string('x', length);

            // Act
            var response = await api.Stages.CreateStage(projectId, stageToCreate);

            // Assert
            Assert.Equal(expectedCode, response.Code);
        }

        [Fact]
        public async void CreateStage_Title_MaxLength_BadRequest()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            stageToCreate.Name = new string('x', 257);

            // Act
            ActStarted();
            var response = await api.Stages.CreateStage(projectId, stageToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateStage_StartDataBetterEndData_BadRequest()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            stageToCreate.StartDate = stageToCreate.StartDate.AddYears(3);

            // Act
            ActStarted();
            var response = await api.Stages.CreateStage(projectId, stageToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateStage_NonexistentParentStage_NotFound()
        {
            // Arrange
            Guid nonexistentParentStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Stages.CreateStage(projectId, nonexistentParentStageId);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.Code);
        }

        [Fact]
        public async void UpdateStage_ChangeAllProperties_NoContentAndGetByIdReturnedExpectedModel()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();

            var stageToUpdate = stage.ToUpdate();

            stageToUpdate.Name = "newTitle";
            stageToUpdate.StartDate = stageToUpdate.StartDate.AddDays(1);
            stageToUpdate.EndDate = stageToUpdate.EndDate.AddDays(-1);

            // Act
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            Assert.Equal(HttpStatusCode.NoContent, response.Code);

            var updatedStage = await api.Stages.GetStageById(stage.Id).Value();

            // Assert
            Assert.Equal(stageToUpdate.Name, updatedStage.Name);
            Assert.Equal(stageToUpdate.StartDate, updatedStage.StartDate);
            Assert.Equal(stageToUpdate.EndDate, updatedStage.EndDate);
        }

        [Fact]
        public async void UpdateStage_NameIsNull_BadRequst()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();

            var stageToUpdate = stage.ToUpdate();

            stageToUpdate.Name = null;

            // Act
            ActStarted();
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            // Assert       
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void UpdateStage_TitleMoreThenMaxLength_BadRequst()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();

            var stageToUpdate = stage.ToUpdate();

            stageToUpdate.Name = new string('x', 257);

            // Act
            ActStarted();
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateStage_StartDataBetterEndData_BadRequst()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();

            var stageToUpdate = stage.ToUpdate();

            var tempDate = stageToUpdate.StartDate;
            stageToUpdate.StartDate = stageToUpdate.EndDate;
            stageToUpdate.EndDate = tempDate;

            // Act
            ActStarted();
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateChildStage_Normal_NoContent()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            var childStage = await api.Stages.CreateStage(projectId, stage.Id).Value();

            var stageToUpdate = childStage.ToUpdate();

            // Act
            var updateResponse = await api.Stages.UpdateStage(childStage.Id, stageToUpdate);

            Assert.Equal(HttpStatusCode.NoContent, updateResponse.Code);

            var getByIdResponse = await api.Stages.GetStageById(childStage.Id);
            StageModel updatedStage = getByIdResponse.Value;

            // Assert
            Assert.Equal(stageToUpdate.Name, updatedStage.Name);
            Assert.Equal(stageToUpdate.StartDate, updatedStage.StartDate);
            Assert.Equal(stageToUpdate.EndDate, updatedStage.EndDate);
        }

        [Fact]
        public async void UpdateChildStage_NameIsNull_BadRequst()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();
            var childStage = await api.Stages.CreateStage(projectId, stage.Id).Value();

            var stageToUpdate = childStage.ToUpdate();

            stageToUpdate.Name = null;

            // Act
            ActStarted();
            var response = await api.Stages.UpdateStage(childStage.Id, stageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void UpdateChildStage_TitleMoreThenMaxLength_BadRequst()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();
            var childStage = await api.Stages.CreateStage(projectId, stage.Id).Value();

            var stageToUpdate = childStage.ToUpdate();

            stageToUpdate.Name = new string('x', 257);

            // Act
            ActStarted();
            var response = await api.Stages.UpdateStage(childStage.Id, stageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateChildStage_StartDataBetterEndData_BadRequst()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();
            var childStage = await api.Stages.CreateStage(projectId, stage.Id).Value();

            var stageToUpdate = childStage.ToUpdate();

            // Sweap
            var tempDate = stageToUpdate.StartDate;
            stageToUpdate.StartDate = stageToUpdate.EndDate;
            stageToUpdate.EndDate = tempDate;

            // Act
            ActStarted();
            var response = await api.Stages.UpdateStage(childStage.Id, stageToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void GetStageById_Normal_ProjectIdContained()
        {
            // Arrange
            var stage = await api.Stages.CreateStage(projectId).Value();

            // Act
            var response = await api.Stages.GetStageById(stage.Id);

            // Assert
            Assert.Equal(projectId, response.Value.ProjectId);
        }

        [Fact]
        public async void CreateStage_Normal_ProjectIdContained()
        {
            // Arrange

            // Act
            var stage = await api.Stages.CreateStage(projectId).Value();

            // Assert
            Assert.Equal(projectId, stage.ProjectId);
        }

        [Fact]
        public async void DeleteStage_EmptyStage_NoContent()
        {
            // Arrange
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            // Act
            var response = await api.Stages.DeleteStage(stageId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteStage_HasSubStages_BadRequest()
        {
            // Arrange
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            await api.Stages.CreateStage(projectId, stageId);

            // Act
            ActStarted();
            var response = await api.Stages.DeleteStage(stageId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void DeleteStage_HasStageMarks_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            await api.Stages.CreateStageMark(stageId, markId).Id();

            // Act
            ActStarted();
            var response = await api.Stages.DeleteStage(stageId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void DeleteStage_AfterDeleteSubStages_NoContent()
        {
            // Arrange
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            Guid subStageId = await api.Stages.CreateStage(projectId, stageId).Id();
            await api.Stages.DeleteStage(subStageId);

            // Act
            var response = await api.Stages.DeleteStage(stageId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteStage_AfterDeleteStageMarks_NoContent()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            await api.StageMarks.DeleteStageMark(stageMarkId);

            // Act
            var response = await api.Stages.DeleteStage(stageId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        private bool AllStagesReceived(IEnumerable<StageModel> allStages, params Guid[] guids)
        {
            return !allStages.Select(p => p.Id).Except(guids).Any();
        }

        private static bool EqualStages(CreateStageModel expected, StageModel actual)
        {
            return expected.Name == actual.Name &&
                    expected.StartDate == actual.StartDate &&
                    expected.EndDate == actual.EndDate;
        }
    }
}
