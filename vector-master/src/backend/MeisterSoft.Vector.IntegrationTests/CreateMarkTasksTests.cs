using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class CreateMarkTasksTests : BaseTests
    {
        public CreateMarkTasksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task CreateMarkTask_StartDateLessStageMarkStartDate_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();

            var start = stage.StartDate;
            var end = stage.EndDate;

            var stageMark = await api.Stages.CreateStageMark(stage.Id, markId,
                start.AddDays(1), end.AddDays(-1)).Value();

            // Act
            var taskToCreate = ModelFactory.Create<CreateMarkTaskModel>();
            taskToCreate.StartDate = stageMark.DateRange.Start.Value.AddDays(-1);
            taskToCreate.EndDate = stageMark.DateRange.End;
            taskToCreate.StageMarkId = stageMark.Id;

            ActStarted();
            var response = await api.MarkTasks.CreateMarkTask(taskToCreate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task CreateMarkTask_EndDateMoreStageMarkEndDate_BadRequest()
        {

            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();

            var start = stage.StartDate;
            var end = stage.EndDate;

            var stageMark = await api.Stages.CreateStageMark(stage.Id, markId,
             start.AddDays(1), end.AddDays(-1)).Value();

            // Act
            var taskToCreate = ModelFactory.Create<CreateMarkTaskModel>();
            taskToCreate.StartDate = stageMark.DateRange.Start;
            taskToCreate.EndDate = stageMark.DateRange.End.Value.AddDays(1);
            taskToCreate.StageMarkId = stageMark.Id;

            ActStarted();
            var response = await api.MarkTasks.CreateMarkTask(taskToCreate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        //todo: добавить 4 теста на обновления MarkTask и rename this test class
    }
}
