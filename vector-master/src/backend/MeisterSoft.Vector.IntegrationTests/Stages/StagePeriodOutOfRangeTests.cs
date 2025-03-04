using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Stages
{
    public class StagePeriodOutOfRangeTests : BaseTests
    {
        public StagePeriodOutOfRangeTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task CreateStage_AsRoot_StartDateLessProjectStartDate_BadRequest()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            var project = await api.Projects.CreateProject(counterpartyId).Value();

            // Act
            stageToCreate.StartDate = project.StartDate.AddDays(-1);
            ActStarted();
            var response = await api.Stages.CreateStage(project.Id, stageToCreate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task CreateStage_AsRoot_EndDateMoreProjectEndDate_BadRequest()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            var project = await api.Projects.CreateProject(counterpartyId).Value();

            // Act
            stageToCreate.EndDate = project.EndDate.AddDays(1);
            ActStarted();
            var response = await api.Stages.CreateStage(project.Id, stageToCreate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task CreateStage_AsSubStage_StartDateLessParentStageStartDate_BadRequest()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var parentStageId = await api.Stages.CreateStage(project.Id).Id();

            // Act
            stageToCreate.StartDate = project.StartDate.AddDays(-1);
            ActStarted();
            var response = await api.Stages.CreateStage(project.Id, stageToCreate, parentStageId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task CreateStage_AsSubStage_EndDateMoreParentStageEndDate_BadRequest()
        {
            // Arrange
            var stageToCreate = ModelFactory.Create<CreateStageModel>();

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            Guid parentStageId = await api.Stages.CreateStage(project.Id).Id();

            // Act
            stageToCreate.EndDate = project.EndDate.AddDays(1);
            ActStarted();
            var response = await api.Stages.CreateStage(project.Id, stageToCreate, parentStageId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_AsRoot_StartDateLessProjectStartDate_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var createdStage = await api.Stages.CreateStage(projectId).Value();

            // Act
            var stageToUpdate = createdStage.ToUpdate();
            stageToUpdate.StartDate = createdStage.StartDate.AddDays(-1);
            ActStarted();
            var response = await api.Stages.UpdateStage(createdStage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_AsRoot_EndDateMoreProjectEndDate_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var createdStage = await api.Stages.CreateStage(projectId).Value();

            // Act
            var stageToUpdate = createdStage.ToUpdate();
            stageToUpdate.EndDate = createdStage.EndDate.AddDays(1);
            ActStarted();
            var response = await api.Stages.UpdateStage(createdStage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_AsSubStage_StartDateLessParentStageStartDate_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid parentStageId = await api.Stages.CreateStage(projectId).Id();
            var createdStage = await api.Stages.CreateStage(projectId, parentStageId).Value();

            // Act
            var stageToUpdate = createdStage.ToUpdate();
            stageToUpdate.StartDate = createdStage.StartDate.AddDays(-1);
            ActStarted();
            var response = await api.Stages.UpdateStage(createdStage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_AsSubStage_EndDateMoreParentStageEndDate_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid parentStageId = await api.Stages.CreateStage(projectId).Id();
            var createdStage = await api.Stages.CreateStage(projectId, parentStageId).Value();

            // Act
            var stageToUpdate = createdStage.ToUpdate();
            stageToUpdate.EndDate = createdStage.EndDate.AddDays(1);
            ActStarted();
            var response = await api.Stages.UpdateStage(createdStage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_HasSubStages_StartDateMoreSubStageStartDate_BadRequest()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            stageToCreate.StartDate = project.StartDate.AddDays(1);
            stageToCreate.EndDate = project.EndDate.AddDays(-1);
            var stage = await api.Stages.CreateStage(project.Id, stageToCreate).Value();

            var subStageToCreate = ModelFactory.Create<CreateStageModel>();
            subStageToCreate.StartDate = stageToCreate.StartDate.AddDays(1);
            subStageToCreate.EndDate = stageToCreate.EndDate.AddDays(-1);
            await api.Stages.CreateStage(project.Id, subStageToCreate, stage.Id).Value();

            //Он не должен влиять
            var anotherSubStageToCreate = ModelFactory.Create<CreateStageModel>();
            anotherSubStageToCreate.StartDate = stageToCreate.StartDate.AddDays(3);
            anotherSubStageToCreate.EndDate = stageToCreate.EndDate.AddDays(-3);
            await api.Stages.CreateStage(project.Id, anotherSubStageToCreate, stage.Id).Value();

            // Act
            var stageToUpdate = stage.ToUpdate();
            stageToUpdate.StartDate = subStageToCreate.StartDate.AddDays(1);
            stageToUpdate.EndDate = subStageToCreate.EndDate;

            ActStarted();
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_HasSubStages_EndDateLessSubStageEndDate_BadRequest()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            stageToCreate.StartDate = project.StartDate.AddDays(1);
            stageToCreate.EndDate = project.EndDate.AddDays(-1);
            var stage = await api.Stages.CreateStage(project.Id, stageToCreate).Value();

            var subStageToCreate = ModelFactory.Create<CreateStageModel>();
            subStageToCreate.StartDate = stageToCreate.StartDate.AddDays(1);
            subStageToCreate.EndDate = stageToCreate.EndDate.AddDays(-1);
            var subStage = await api.Stages.CreateStage(project.Id, subStageToCreate, stage.Id).Value();

            //Он не должен влиять
            var anotherSubStageToCreate = ModelFactory.Create<CreateStageModel>();
            anotherSubStageToCreate.StartDate = stageToCreate.StartDate.AddDays(3);
            anotherSubStageToCreate.EndDate = stageToCreate.EndDate.AddDays(-3);
            await api.Stages.CreateStage(project.Id, anotherSubStageToCreate, stage.Id).Value();

            // Act
            var stageToUpdate = stage.ToUpdate();
            stageToUpdate.StartDate = subStage.StartDate;
            stageToUpdate.EndDate = subStage.EndDate.AddDays(-1);
            ActStarted();
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_HasStageMarks_StartDateMoreStageMarkStartDate_BadRequest()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            stageToCreate.StartDate = project.StartDate.AddDays(1);
            stageToCreate.EndDate = project.EndDate.AddDays(-1);
            var stage = await api.Stages.CreateStage(project.Id, stageToCreate).Value();

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid anotherMarkId = await api.Marks.CreateMark(folderId).Id();

            var start = stageToCreate.StartDate;
            var end = stageToCreate.EndDate;

            var stageMark = await api.Stages.CreateStageMark(stage.Id, markId, start.AddDays(1), end.AddDays(-1)).Value();

            // Она не должна влиять
            await api.Stages.CreateStageMark(stage.Id, anotherMarkId, start.AddDays(3), end.AddDays(-3));

            // Act
            var stageToUpdate = stage.ToUpdate();
            stageToUpdate.StartDate = stageMark.DateRange.Start.Value.AddDays(1);
            stageToUpdate.EndDate = stageMark.DateRange.End.Value;
            ActStarted();
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateStage_HasStageMarks_EndDateLessStageMarkEndDate_BadRequest()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            stageToCreate.StartDate = project.StartDate.AddDays(1);
            stageToCreate.EndDate = project.EndDate.AddDays(-1);
            var stage = await api.Stages.CreateStage(project.Id, stageToCreate).Value();

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid anotherMarkId = await api.Marks.CreateMark(folderId).Id();

            var start = stageToCreate.StartDate;
            var end = stageToCreate.EndDate;

            var stageMark = await api.Stages.CreateStageMark(stage.Id, markId, start.AddDays(1), end.AddDays(-1)).Value();

            // Она не должна влиять
            await api.Stages.CreateStageMark(stage.Id, anotherMarkId, start.AddDays(3), end.AddDays(-3));

            // Act
            var stageToUpdate = stage.ToUpdate();
            stageToUpdate.StartDate = stageMark.DateRange.Start.Value;
            stageToUpdate.EndDate = stageMark.DateRange.End.Value.AddDays(-1);
            ActStarted();
            var response = await api.Stages.UpdateStage(stage.Id, stageToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }
    }
}
