using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.TotalLaborAccounting
{
    public sealed class GetTasksTests : BaseTests
    {
        private readonly DateTime from;
        private readonly DateTime to;
        private readonly Guid currentUserId;
        private readonly int plannedHours;
        private readonly int actualHours;
        private readonly DateTime date;

        private ProjectGetModel project;
        private StageMarkModel stageMark;
        private TaskModel markTask;
        private TeamModel team;

        public GetTasksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            from = DateTime.UtcNow.AddYears(-1);
            to = DateTime.UtcNow.AddYears(+1);
            currentUserId = Users.Tester.Id;
            plannedHours = 3;
            actualHours = 5;
            date = DateTime.UtcNow;
        }

        public async override Task InitializeAsync()
        {
            await base.InitializeAsync();

            (ProjectGetModel project, StageMarkModel stageMark, TaskModel markTask) = await MakeTimeAct(date);

            this.project = project;
            this.markTask = markTask;
            this.stageMark = stageMark;
        }

        private async Task<(ProjectGetModel project, StageMarkModel stageMark, TaskModel task)> MakeTimeAct(DateTime actDate)
        {
            team = await api.Teams.CreateTeam().Value();
            await api.Teams.UpdateUsersInTeam(team.Id, new Guid[] { currentUserId });

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new Guid[] { team.Id });
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, currentUserId);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(currentUserId, markTask.Id).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = markTask.Id,
                UserId = currentUserId,
                Date = actDate,
                Minutes = plannedHours
            });

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);

            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                UserId = currentUserId,
                Date = actDate,
                Minutes = actualHours
            });
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                UserId = currentUserId,
                Days = new[] { actDate },
                Status = TimesheetStatus.Accepted
            });


            return (project, stageMark, markTask);
        }

        [Fact]
        public async Task MakeTimeActOnAnotherProject_TimeActDidNotAffect()
        {
            // Arrange 
            var oldTeamId = team.Id;
            var _ = await MakeTimeAct(date);

            // Act
            var tasks = await api.TotalLaborAccounting.GetTasksByProjectAndTeamAndUser(project.Id, currentUserId, oldTeamId, from, to).Value();

            // Assert
            var expectedTask = tasks.First(p => p.TaskId == markTask.Id);

            Assert.Equal(plannedHours, expectedTask.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedTask.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task MakeTimeActEarlierThenFrom_TimeActDidNotAffect()
        {
            // Arrange 
            var oldTeamId = team.Id;
            var _ = await MakeTimeAct(from.AddDays(-1));

            // Act
            var tasks = await api.TotalLaborAccounting.GetTasksByProjectAndTeamAndUser(project.Id, currentUserId, oldTeamId, from, to).Value();

            // Assert
            var expectedTask = tasks.First(p => p.TaskId == markTask.Id);

            Assert.Equal(plannedHours, expectedTask.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedTask.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task MakeTimeActToServiceTask_TimeActDidNotAffect()
        {
            // Arrange 
            var serviceTask = await api.ServiceTasks.CreateServiceTask().Value();

            var userServiceTaskId = await api.UserTasks.AttachUserToTask(currentUserId, serviceTask.Id).Value();

            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = serviceTask.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = plannedHours
            });

            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                UserTaskId = null,
                TaskId = serviceTask.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = actualHours
            });

            // Act
            var tasks = await api.TotalLaborAccounting.GetTasksByProjectAndTeamAndUser(project.Id, currentUserId, team.Id, from, to).Value();

            // Assert
            var expectedTask = tasks.First(p => p.TaskId == markTask.Id);

            Assert.Equal(plannedHours, expectedTask.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedTask.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task MakeTimeActByAnotherUser_TimeActDidNotAffect()
        {
            // Arrange 
            var anotherUser = Users.Employee1;
            await api.Auth.Login(anotherUser);
            await api.Teams.UpdateUsersInTeam(team.Id, new[] { anotherUser.Id });
            await api.StageMarks.UpdateTeams(stageMark.Id, new[] { team.Id });
            var anotherMarkTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var anotherUserTaskId = await api.UserTasks.AttachUserToTask(anotherUser.Id, anotherMarkTask.Id).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = anotherMarkTask.Id,
                UserId = anotherUser.Id,
                Date = date,
                Minutes = plannedHours
            });

            await api.UserTasks.ChangeUserTaskStatus(anotherMarkTask.Id, UserTaskStatus.InProgress, message: null);

            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                UserTaskId = anotherUserTaskId,
                TaskId = anotherMarkTask.Id,
                UserId = anotherUser.Id,
                Date = date,
                Minutes = actualHours
            });

            await api.Auth.Login(Users.Tester);

            // Act
            var tasks = await api.TotalLaborAccounting.GetTasksByProjectAndTeamAndUser(project.Id, currentUserId, team.Id, from, to).Value();

            // Assert
            var expectedTask = tasks.First(p => p.TaskId == markTask.Id);

            Assert.Equal(plannedHours, expectedTask.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedTask.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task MakeTimeActToTwoTasks_ExpectedTimeActInItTasks()
        {
            // Arrange 
            int anotherPlannedHours = 5;
            int anotherActualHours = 4;

            var anotherMarkTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(currentUserId, anotherMarkTask.Id).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = anotherMarkTask.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = anotherPlannedHours
            });

            await api.UserTasks.ChangeUserTaskStatus(anotherMarkTask.Id, UserTaskStatus.InProgress, message: null);

            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                UserTaskId = userTaskId,
                TaskId = anotherMarkTask.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = anotherActualHours
            });
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = anotherMarkTask.Id,
                UserId = currentUserId,
                Days = new[] { date },
                Status = TimesheetStatus.Accepted
            });

            // Act
            var tasks = await api.TotalLaborAccounting.GetTasksByProjectAndTeamAndUser(project.Id, currentUserId, team.Id, from, to).Value();

            // Assert
            var expectedTask = tasks.First(p => p.TaskId == markTask.Id);
            var expectedAnotherTask = tasks.First(p => p.TaskId == anotherMarkTask.Id);

            Assert.Equal(plannedHours, expectedTask.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedTask.TotalAcceptedActualMinutes);

            Assert.Equal(anotherPlannedHours, expectedAnotherTask.TotalPlannedMinutes);
            Assert.Equal(anotherActualHours, expectedAnotherTask.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task ManyTasksWithDifferentStatuses_CorrectStatusOnAllTasks()
        {
            // Arrange 
            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.Paused, message: "anyMessage");

            var anotherMarkTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(currentUserId, anotherMarkTask.Id).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = anotherMarkTask.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = 0
            });
            await api.UserTasks.ChangeUserTaskStatus(anotherMarkTask.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(anotherMarkTask.Id, UserTaskStatus.InReview, message: null);

            // Act
            var tasks = await api.TotalLaborAccounting.GetTasksByProjectAndTeamAndUser(project.Id, currentUserId, team.Id, from, to).Value();

            // Assert
            var taskPaused = tasks.First(p => p.TaskId == markTask.Id);
            var taskInReview = tasks.First(p => p.TaskId == anotherMarkTask.Id);

            Assert.Equal(UserTaskStatus.Paused, taskPaused.AggregateStatus);
            Assert.Equal(UserTaskStatus.InReview, taskInReview.AggregateStatus);
        }
    }
}
