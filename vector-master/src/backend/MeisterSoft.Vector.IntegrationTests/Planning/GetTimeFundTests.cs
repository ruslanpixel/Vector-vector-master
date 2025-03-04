using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Planning
{
    public class GetTimeFundTests : BaseTests
    {
        public GetTimeFundTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task SetPlannedTimeToWorkingByDefaultScheme_ResultByEmployeeEqualToExpected()
        {
            // Arrange
            DateTime date = new DateTime(2020, 05, 27).Date;
            const int minutesToPlanned = 60;

            var main = Users.Tester;
            var teamLeader = Users.Teamleader1;
            var employee = Users.Employee1;

            var defaultWorkingMinutes = (await api.Calendar.GetScheme().Value()).WorkingHours * 60;

            var teamId = await api.CreateTeamWithUsers(teamLeader.Id, employee.Id);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder.Id).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, main.Id);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var task = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var userTaskId = await api.UserTasks.AttachUserToTask(employee, task).Value();
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                TaskId = task.Id,
                UserId = employee.Id,
                Minutes = minutesToPlanned,
                Date = date
            });

            await api.Auth.Login(teamLeader);

            // Act
            var timeFund = await api.Planning.GetTimeFund(date, date).Value();

            // Assert
            var actualTimeFundDate = timeFund.Teams.First().Users.First(user => user.UserId == employee.Id).Dates.First();
            Assert.Equal(defaultWorkingMinutes - minutesToPlanned, actualTimeFundDate.AvailableWorkingMinutes);
        }
    }
}
