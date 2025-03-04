using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.PlanningReport
{
    public class PlanningReportDataTests : BaseTests
    {
        private const int plannedHours = 1;

        private readonly Guid userId;

        private readonly DateTime date;
        private DateTime from;
        private DateTime to;

        private Guid folderId;
        private Guid markId;
        private Guid projectId;
        private Guid stageId;

        private string startedContent;

        public PlanningReportDataTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Tester.Id;
            date = DateTime.Parse("2019-03-13T00:00:00Z").ToUniversalTime();

            from = date.AddDays(-1);
            to = date.AddDays(1);
        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();

            folderId = await api.Folders.CreateFolder().Id();
            markId = await api.Marks.CreateMark(folderId).Id();
            Guid teamId = await api.CreateTeamWithUsers(userId);
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });

            projectId = await api.Projects.CreateProject(counterpartyId).Id();
            await api.Projects.SetManager(projectId, userId);
            stageId = await api.Stages.CreateStage(projectId).Id();

            startedContent = await api.PlanningReport.GetData(from, to).Content();
        }

        [Fact]
        public async void SetPlannedTimeToMarkTasks_DayWithPlannedHoursInServiceTaskContainsShortName()
        {
            // Arrange    
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            var markTaskModelToCreate = ModelFactory.Create<CreateMarkTaskModel>();
            markTaskModelToCreate.StageMarkId = stageMarkId;

            Guid markTaskId = await api.MarkTasks.CreateMarkTask(markTaskModelToCreate).Id();

            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new Guid[] { userId });
            await api.UserTasks.AttachUserToTask(userId, markTaskId);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                UserId = userId,
                Date = date,
                TaskId = markTaskId,
                Minutes = plannedHours
            });

            var serviceTask = await api.ServiceTasks.CreateServiceTask().Value();
            await api.UserTasks.AttachUserToTask(userId, serviceTask.Id);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                UserId = userId,
                Date = date,
                TaskId = serviceTask.Id,
                Minutes = 3
            });

            // Act
            var response = await ResponseWaiter.GetWaitRespose(
                     action: async () => await api.PlanningReport.GetData(from, to),
                     continuationCondition: r => startedContent == r.Content);

            var planningReportDataModels = response.Value;

            // Assert
            var expectedModel = planningReportDataModels.FirstOrDefault(m => m.UserId == userId && m.TaskId == markTaskId);
            Assert.NotNull(expectedModel);
            var expectedDay = expectedModel.Days.FirstOrDefault(d => d.Date == date);
            Assert.NotNull(expectedDay);

            Assert.Equal(serviceTask.ShortName, expectedDay.ServiceTaskShortName);
        }

        [Fact]
        public async void SetPlannedTimeToMarkTasks_DayWithAttachedServiceTaskNotContainsShortName()
        {
            // Arrange    
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            var markTaskModelToCreate = ModelFactory.Create<CreateMarkTaskModel>();
            markTaskModelToCreate.StageMarkId = stageMarkId;

            Guid markTaskId = await api.MarkTasks.CreateMarkTask(markTaskModelToCreate).Id();

            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Teams.UpdateUsersInTeam(teamId, new Guid[] { userId });
            await api.UserTasks.AttachUserToTask(userId, markTaskId);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                UserId = userId,
                Date = date,
                TaskId = markTaskId,
                Minutes = plannedHours
            });

            Guid serviceTaskId = await api.ServiceTasks.CreateServiceTask().Id();
            await api.UserTasks.AttachUserToTask(userId, serviceTaskId);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                UserId = userId,
                Date = date,
                TaskId = serviceTaskId,
                Minutes = 0
            });

            // Act
            var response = await ResponseWaiter.GetWaitRespose(
                     action: async () => await api.PlanningReport.GetData(from, to),
                     continuationCondition: r => startedContent == r.Content);

            var planningReportDataModels = response.Value;

            // Assert
            var expectedModel = planningReportDataModels.FirstOrDefault(m => m.UserId == userId && m.TaskId == markTaskId);
            Assert.NotNull(expectedModel);
            var expectedDay = expectedModel.Days.FirstOrDefault(d => d.Date == date);
            Assert.NotNull(expectedDay);

            Assert.Null(expectedDay.ServiceTaskShortName);
        }
    }
}
