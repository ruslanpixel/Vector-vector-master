using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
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
    public class GetTeamsTests : BaseTests
    {
        private readonly DateTime from;
        private readonly DateTime to;
        private readonly Guid currentUserId;
        private readonly int plannedHours1;
        private readonly int actualHours1;
        private readonly int plannedHours2;
        private readonly int actualHours2;
        private readonly DateTime date;

        public GetTeamsTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            from = DateTime.UtcNow.AddYears(-1);
            to = DateTime.UtcNow.AddYears(+1);
            currentUserId = Users.Tester.Id;
            plannedHours1 = 7;
            actualHours1 = 5;
            plannedHours2 = 4;
            actualHours2 = 1;
            date = DateTime.UtcNow;
        }

        [Fact]
        public async Task AttachTeamToDifferentStageMarks_TeamDataAggregated()
        {
            // Arrange
            var currentUserId = Users.Tester.Id;
            var team = await api.Teams.CreateTeam().Value();
            await api.Teams.UpdateUsersInTeam(team.Id, new Guid[] { currentUserId });
            var folder = await api.Folders.CreateFolder().Value();
            var mark1 = await api.Marks.CreateMark(folder).Value();
            var mark2 = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark1.Id, new Guid[] { team.Id });
            await api.Marks.UpdateTeamsByMark(mark2.Id, new Guid[] { team.Id });
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, currentUserId);

            //1 
            var stage1 = await api.Stages.CreateStage(project).Value();
            var stageMark1 = await api.Stages.CreateStageMark(stage1, mark1).Value();
            var markTask1 = await api.MarkTasks.CreateMarkTask(stageMark1).Value();
            var userTaskId1 = await api.UserTasks.AttachUserToTask(currentUserId, markTask1.Id).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = markTask1.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = plannedHours1
            });
            await api.UserTasks.ChangeUserTaskStatus(markTask1.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                UserTaskId = userTaskId1,
                TaskId = markTask1.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = actualHours1
            });
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId1,
                UserId = currentUserId,
                Status = TimesheetStatus.Accepted,
                TaskId = markTask1.Id,
                Days = new[] { date }
            });

            //2
            var stage2 = await api.Stages.CreateStage(project).Value();
            var stageMark2 = await api.Stages.CreateStageMark(stage2, mark2).Value();
            var markTask2 = await api.MarkTasks.CreateMarkTask(stageMark2).Value();
            var userTaskId2 = await api.UserTasks.AttachUserToTask(currentUserId, markTask2.Id).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = markTask2.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = plannedHours2
            });
            await api.UserTasks.ChangeUserTaskStatus(markTask2.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                UserTaskId = userTaskId2,
                TaskId = markTask2.Id,
                UserId = currentUserId,
                Date = date,
                Minutes = actualHours2
            });
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId2,
                UserId = currentUserId,
                Status = TimesheetStatus.Accepted,
                TaskId = markTask2.Id,
                Days = new[] { date }
            });

            // Act
            var teams = await api.TotalLaborAccounting.GetTeamsByProject(project.Id, from, to).Value();

            // Assert
            Assert.Single(teams);

            var teamRow = teams.First();

            Assert.Equal(plannedHours1 + plannedHours2, teamRow.TotalPlannedMinutes);
            Assert.Equal(actualHours1 + actualHours2, teamRow.TotalAcceptedActualMinutes);
        }

        // На соседний марке другая команда
        [Fact]
        public async Task GetProjects_AsTeamleder_TeamsOnAnotherMarks_ByAnotherTeamlederHoursNotViewed()
        {
            var team1 = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(team1, new[] { Users.Teamleader1.Id, Users.Employee1.Id });

            var team2 = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(team2, new[] { Users.Teamleader2.Id, Users.Employee2.Id });

            var folder = await api.Folders.CreateFolder().Id();

            var mark1 = await api.Marks.CreateMark(folder).Id();
            await api.Marks.UpdateTeamsByMark(mark1, new[] { team1 });

            var mark2 = await api.Marks.CreateMark(folder).Id();
            await api.Marks.UpdateTeamsByMark(mark2, new[] { team2 });

            var project = await api.Projects.CreateProject(counterpartyId).Id();

            var stage = await api.Stages.CreateStage(project).Id();

            var stageMark1 = await api.Stages.CreateStageMark(stage, mark1).Id();
            var markTask1 = await api.MarkTasks.CreateMarkTask(stageMark1).Id();

            var stageMark2 = await api.Stages.CreateStageMark(stage, mark2).Id();
            var markTask2 = await api.MarkTasks.CreateMarkTask(stageMark2).Id();

            await api.UserTasks.AttachUserToTask(Users.Employee1.Id, markTask1);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                Date = date,
                Minutes = plannedHours1,
                TaskId = markTask1,
                UserId = Users.Employee1.Id
            });

            await api.UserTasks.AttachUserToTask(Users.Employee2.Id, markTask2);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                Date = date,
                Minutes = plannedHours2,
                TaskId = markTask2,
                UserId = Users.Employee2.Id
            });

            await api.Auth.Login(Users.Teamleader1);
            var response = await api.TotalLaborAccounting.GetProjects(from, to);

            var expectedProject = response.Value.First(p => p.ProjectId == project);

            Assert.Equal(plannedHours1, expectedProject.TotalPlannedMinutes);
        }

        // На этой же марке другая команда
        [Fact]
        public async Task GetProjects_AsTeamleder_TeamsOnSomeMark_ByAnotherTeamlederHoursNotViewed()
        {
            var team1 = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(team1, new[] { Users.Teamleader1.Id, Users.Employee1.Id });

            var team2 = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(team2, new[] { Users.Teamleader2.Id, Users.Employee2.Id });

            var folder = await api.Folders.CreateFolder().Id();

            var mark1 = await api.Marks.CreateMark(folder).Id();
            await api.Marks.UpdateTeamsByMark(mark1, new[] { team1, team2 });

            var project = await api.Projects.CreateProject(counterpartyId).Id();

            var stage = await api.Stages.CreateStage(project).Id();

            var stageMark1 = await api.Stages.CreateStageMark(stage, mark1).Id();
            var markTask1 = await api.MarkTasks.CreateMarkTask(stageMark1).Id();
            var markTask2 = await api.MarkTasks.CreateMarkTask(stageMark1).Id();

            await api.UserTasks.AttachUserToTask(Users.Employee1.Id, markTask1);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                Date = date,
                Minutes = plannedHours1,
                TaskId = markTask1,
                UserId = Users.Employee1.Id
            });

            await api.UserTasks.AttachUserToTask(Users.Employee2.Id, markTask2);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                Date = date,
                Minutes = plannedHours2,
                TaskId = markTask2,
                UserId = Users.Employee2.Id
            });

            await api.Auth.Login(Users.Teamleader1);
            var response = await api.TotalLaborAccounting.GetProjects(from, to);

            var expectedProject = response.Value.First(p => p.ProjectId == project);

            Assert.Equal(plannedHours1, expectedProject.TotalPlannedMinutes);
        }
    }
}
