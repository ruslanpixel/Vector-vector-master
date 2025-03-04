using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Charting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.TotalLaborAccounting
{
    public sealed class CommonTests : BaseTests
    {
        private readonly DateTime from;
        private readonly DateTime to;
        private readonly Guid currentUserId;
        private readonly int plannedHours;
        private readonly int actualHours;
        private readonly DateTime date;

        private ProjectGetModel project;
        private TeamModel team;
        private TaskModel markTask;

        public CommonTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            from = DateTime.UtcNow.AddYears(-1);
            to = DateTime.UtcNow.AddYears(+1);
            currentUserId = Users.Tester.Id;
            plannedHours = 7;
            actualHours = 5;
            date = DateTime.UtcNow;
        }

        public async override Task InitializeAsync()
        {
            await base.InitializeAsync();

            team = await api.Teams.CreateTeam().Value();
            await api.Teams.UpdateUsersInTeam(team.Id, new Guid[] { currentUserId });

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new Guid[] { team.Id });
            project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, currentUserId);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(currentUserId, markTask.Id).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = markTask.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = plannedHours
            });

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);

            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = actualHours
            });
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                UserId = currentUserId,
                Status = TimesheetStatus.Accepted,
                TaskId = markTask.Id,
                Days = new[] { date }
            });
        }

        [Fact]
        public async Task GetProjects()
        {
            // Arrange 

            // Act
            var projects = await api.TotalLaborAccounting.GetProjects(from, to).Value();

            // Assert
            var expectedProject = projects.First(p => p.ProjectId == project.Id);

            Assert.Equal(project.Name, expectedProject.ProjectName);
            Assert.Equal(plannedHours, expectedProject.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedProject.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task GetProjectsChart()
        {
            // Arrange 

            // Act
            var response = await api.TotalLaborAccounting.GetChart(from, to, TimeChartStep.PerQuarter);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async Task GetTeams()
        {
            // Arrange 

            // Act
            var teams = await api.TotalLaborAccounting.GetTeamsByProject(project.Id, from, to).Value();

            // Assert
            var expectedTeam = teams.First(p => p.TeamId == team.Id);

            Assert.Equal(team.Name, expectedTeam.TeamName);
            Assert.Equal(plannedHours, expectedTeam.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedTeam.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task GetTeamsChart()
        {
            // Arrange 

            // Act
            var response = await api.TotalLaborAccounting.GetByProjectChart(project.Id, from, to, TimeChartStep.PerQuarter);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async Task GetUsers()
        {
            // Arrange 

            // Act
            var users = await api.TotalLaborAccounting.GetUsersByProjectAndTeam(project.Id, team.Id, from, to).Value();

            // Assert
            var userTeam = users.First(p => p.UserId == currentUserId);

            Assert.Equal(plannedHours, userTeam.TotalPlannedMinutes);
            Assert.Equal(actualHours, userTeam.TotalAcceptedActualMinutes);
        }

        [Fact]
        public async Task GetTasks()
        {
            // Arrange 

            // Act
            var tasks = await api.TotalLaborAccounting.GetTasksByProjectAndTeamAndUser(project.Id, currentUserId, team.Id, from, to).Value();

            // Assert
            var expectedTask = tasks.First(p => p.TaskId == markTask.Id);

            Assert.Equal(plannedHours, expectedTask.TotalPlannedMinutes);
            Assert.Equal(actualHours, expectedTask.TotalAcceptedActualMinutes);
        }
    }
}
