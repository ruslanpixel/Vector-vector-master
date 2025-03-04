using System;
using System.Threading.Tasks;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.UserTasks
{
    public class ChangeAttachedUserTests : BaseTests
    {
        public ChangeAttachedUserTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();
        }

        [Fact]
        public async void InProgressToReview_AttachedUserNotChanged_NewIterationCreated()
        {
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new[] { Users.Tester.Id });

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();
            Guid markTaskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            await api.UserTasks.AttachUserToTask(Users.Tester.Id, markTaskId);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InProgress, null);

            // Act            
            var response = await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InReview, null);

            // Assert
            var iterations = await api.Tasks.GetIterations(markTaskId).Value();
            Assert.Single(iterations);
        }

        [Fact]
        public async void FromDeclinedToReview_NewIterationCreated()
        {
            const int iterationWithDeclinedIteration = 1;
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new[] { Users.Tester.Id });

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();
            Guid markTaskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            await api.UserTasks.AttachUserToTask(Users.Tester.Id, markTaskId);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InProgress, null);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InReview, null);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.Decline, null);
            var iterations = await api.Tasks.GetIterations(markTaskId).Value();

            // Act            
            var response = await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InReview, null);

            // Assert
            var iterationsAfterDecline = await api.Tasks.GetIterations(markTaskId).Value();
            Assert.True(iterations.Length + iterationWithDeclinedIteration == iterationsAfterDecline.Length);
        }

        [Fact]
        public async void InProgressToReview_AfterChangingAttachedUser_NewIterationNotCreated()
        {
            // Arrange
            const int expectedIterationsCount = 1;
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new[] { Users.Tester.Id, Users.Employee1.Id });

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();
            Guid markTaskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            await api.UserTasks.AttachUserToTask(Users.Tester.Id, markTaskId);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InProgress, null);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.Paused, "Move to paused");
            await api.UserTasks.ChangeAttachedUser(Users.Employee1.Id, markTaskId);
            await api.Auth.Login(Users.Employee1);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InProgress, null);

            // Act            
            var response = await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InReview, null);

            // Assert
            var iterations = await api.Tasks.GetIterations(markTaskId).Value();
            Assert.True(iterations.Length == expectedIterationsCount);
        }

        [Fact]
        public async void UpdateTask_HasPausedAggregateStatus_TaskUpdated()
        {
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new[] { Users.Tester.Id });

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();
            await api.UserTasks.AttachUserToTask(Users.Tester.Id, markTask.Id);
            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, null);
            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.Paused, "TestPausedMessage!");

            // Act        
            var expectedTask = markTask.ToUpdate();
            expectedTask.Name = "TestName";
            expectedTask.Description = "Description";
            expectedTask.StartDate = expectedTask.StartDate?.AddDays(1);
            expectedTask.EndDate = expectedTask.EndDate?.AddDays(-1);
            var response = await api.Tasks.UpdateTask(markTask.Id, expectedTask);

            // Assert
            var actualTask = await api.Tasks.GetTaskDetail(markTask.Id).Value();
            Assert.Equal(expectedTask.Description, actualTask.TaskDescription);
            Assert.Equal(expectedTask.Name, actualTask.TaskName);
            Assert.Equal(expectedTask.StartDate, actualTask.TaskDuration.Start);
            Assert.Equal(expectedTask.EndDate, actualTask.TaskDuration.End);
        }

        [Fact]
        public async void ChangeUser_OldUserChanged_OldUserTaskMovedToDoneStatus()
        {
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new[] { Users.Tester.Id, Users.Employee1.Id });

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();
            var markTaskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            await api.UserTasks.AttachUserToTask(Users.Tester.Id, markTaskId);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InProgress, null);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.Paused, "TestPausedMessage!");

            // Act        
            var response = await api.UserTasks.ChangeAttachedUser(Users.Employee1.Id, markTaskId);

            // Assert
            var userTaskStatus = (await api.UserTasks.GetUserTaskStatus(markTaskId, Users.Tester.Id)).Value;
            Assert.True(userTaskStatus.Status == UserTaskStatus.Done);
        }

        //TODO: Добавить тест на то что у старого сотрудника изменится время, уточнить у саши где это вытянуть!
    }
}