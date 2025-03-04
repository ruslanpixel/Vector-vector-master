using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public sealed class GetTaskDetailTests : BaseTests
    {
        private FolderModel folder;
        private MarkModel mark;
        private TestUser user;

        public GetTaskDetailTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            user = Users.Tester;

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();

            Guid teamId = await api.CreateTeamWithUsers(user.Id);
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });
        }

        [Fact]
        public async Task GeneralTest()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            Guid userTaskId = await api.UserTasks.AttachUserToTask(user, markTask).Value();
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);

            // Act
            var taskDetailModel = await api.Tasks.GetTaskDetail(markTask).Value();

            // Assert
            Assert.Equal(project.Id, taskDetailModel.ProjectId);
            Assert.Equal(project.Name, taskDetailModel.ProjectName);
            Assert.Equal(new[] { stage.Name }, taskDetailModel.Path);
            Assert.Equal(markTask.Id, taskDetailModel.TaskId);
            Assert.Equal(markTask.Name, taskDetailModel.TaskName);
            Assert.Equal(stageMark.Id, taskDetailModel.StageMarkId);
            Assert.Equal(mark.Title, taskDetailModel.StageMarkName);
            Assert.Equal(markTask.Description, taskDetailModel.TaskDescription);
            Assert.NotNull(taskDetailModel.TaskDuration);
            Assert.Equal(markTask.StartDate, taskDetailModel.TaskDuration.Start);
            Assert.Equal(markTask.EndDate, taskDetailModel.TaskDuration.End);
            Assert.Equal(stageMark.DateRange.Start, taskDetailModel.StageMarkDuration.Start);
            Assert.Equal(stageMark.DateRange.End, taskDetailModel.StageMarkDuration.End);
            Assert.Equal(UserTaskStatus.InProgress, taskDetailModel.TaskAggregateStatus);
            Assert.Equal(user.Id, taskDetailModel.Performer.UserId);
            Assert.Equal(userTaskId, taskDetailModel.UserTaskId);
        }

        [Fact]
        public async Task NonexistentTask_NotFound()
        {
            // Arrange
            Guid nonexistentTask = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Tasks.GetTaskDetail(nonexistentTask);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async Task PartMarkName_EqualToExpected()
        {
            // Arrange
            var partMark1 = await api.Marks.AddPartMark(mark).Value();
            var partMark2 = await api.Marks.AddPartMark(mark).Value();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMarkFromPartMark2 = await api.Stages.CreateStageMark(stage.Id, partMark2.Id).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMarkFromPartMark2).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(user, markTask);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);

            // Act
            var taskDetailModel = await api.Tasks.GetTaskDetail(markTask).Value();

            // Assert
            Assert.Equal($"{mark.Title} {partMark2.Index + 1}", taskDetailModel.StageMarkName);
        }

        [Fact]
        public async Task TaskHasDetachedUser_UserNull_StatusNew()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(user, markTask);
            await api.UserTasks.DetachUserFromTask(user, markTask);

            // Act
            var taskDetailModel = await api.Tasks.GetTaskDetail(markTask).Value();

            // Assert
            Assert.Null(taskDetailModel.Performer);
            Assert.Equal(UserTaskStatus.New, taskDetailModel.TaskAggregateStatus);
        }

        [Fact]
        public async Task PathHasSubstage_PathCorrenct()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var parentStage = await api.Stages.CreateStage(project).Value();
            var subStage = await api.Stages.CreateStage(project, parentStage).Value();
            var stageMark = await api.Stages.CreateStageMark(subStage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(user, markTask);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);

            // Act
            var taskDetailModel = await api.Tasks.GetTaskDetail(markTask).Value();

            // Assert
            Assert.Equal(new[] { subStage.Name, parentStage.Name }, taskDetailModel.Path);
        }
    }
}
