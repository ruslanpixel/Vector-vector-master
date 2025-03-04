using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public sealed class GetEmployeeHoursTests : BaseTests
    {
        private Guid userId;

        private readonly DateTime date;
        private readonly int plannedHoursByMarkTask;
        private readonly int actualHoursByMarkTask;

        public GetEmployeeHoursTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Tester.Id;

            date = new DateTime(year: 2018, month: 12, day: 5).ToUniversalTime();
            plannedHoursByMarkTask = 5;
            actualHoursByMarkTask = 3;
        }

        [Fact]
        public async Task ForCurrentUserByMarkTasks_ExpectedPlannedAndActualHours()
        {
            // Arrange
            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new Guid[] { userId });
            await api.StageMarks.AttachTeams(stageMark.Id, new[] { teamId });
            Guid markTaskId = await api.MarkTasks.CreateMarkTask(stageMark.Id).Id();
            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTaskId).Value();

            await SetPlannedActualHours(markTaskId, plannedHoursByMarkTask, actualHoursByMarkTask, userTaskId);

            //Act
            var response = await api.Analytics.GetEmployeeHours(project.Id);

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var totalEmployeeHours = response.Value.FirstOrDefault(u => u.Employee.Id == userId);

            Assert.Equal(plannedHoursByMarkTask, totalEmployeeHours.TotalPlannedMinutes);
            Assert.Equal(actualHoursByMarkTask, totalEmployeeHours.TotalActualMinutes);
        }

        private async Task SetPlannedActualHours(Guid taskId, int plannedHours, int actualHours, Guid userTaskId)
        {
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                Date = date,
                TaskId = taskId,
                Minutes = plannedHours,
                UserId = userId
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = taskId,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            await api.UserTasks.SetActualTime(new ActualTimePostModel
            {
                TaskId = taskId,
                UserTaskId = userTaskId,
                Date = date,
                Minutes = actualHours,
                UserId = userId
            });
        }
    }
}
