using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.UserTasks
{
    public class SetActualTimeTests : BaseTests
    {

        private Guid userId;

        private FolderModel folder;
        private MarkModel mark;

        public SetActualTimeTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Tester.Id;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();

            Guid teamId = await api.CreateTeamWithUsers(userId);
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });
        }

        [Fact]
        public async void SetActualTime_Normal_NoContent()
        {
            // Arrange
            DateTime date = new DateTime(2018, 12, 5).ToUniversalTime();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            // Act
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 2,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void SetActualTime_MoreThen24_BadRequest()
        {
            // Arrange
            DateTime date = new DateTime(2018, 12, 5).ToUniversalTime();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Minutes = 33 * 60,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void SetActualTime_ToManyTasks_TotalMoreThen24_BadRequest()
        {
            // Arrange

            DateTime date = new DateTime(2018, 12, 5).ToUniversalTime();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();

            var markTask1 = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var markTask2 = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            var markTask3 = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId1 = await api.UserTasks.AttachUserToTask(userId, markTask1.Id).Value();
            Guid userTaskId2 = await api.UserTasks.AttachUserToTask(userId, markTask2.Id).Value();
            Guid userTaskId3 = await api.UserTasks.AttachUserToTask(userId, markTask3.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId1,
                Minutes = 3 * 60,
                TaskId = markTask1.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId2,
                Minutes = 3 * 60,
                TaskId = markTask2.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId3,
                Minutes = 3 * 60,
                TaskId = markTask3.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask1.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask2.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask3.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId1,
                TaskId = markTask1.Id,
                Minutes = 10 * 60,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId2,
                TaskId = markTask2.Id,
                Minutes = 10 * 60,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId3,
                TaskId = markTask3.Id,
                Minutes = 10 * 60,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void SetActualTime_ResetsOnSingleTask_NoContent()
        {
            // Arrange

            DateTime date = new DateTime(2018, 12, 5).ToUniversalTime();

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 2,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 3,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void SetActualTime_AfterDecline_StatusChangedToFixed()
        {
            // Arrange

            DateTime date = data.date_2018dec5;
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 2,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                UserId = userId,
                Status = TimesheetStatus.Declined,
                Days = new[] { date }
            });

            await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 1,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            var dates = await api.Tasks.GetDates(markTask.Id).Value();


            // Assert
            var acceptStatus = dates.Dates.First(dateModel => dateModel.Date == date).Status;
            Assert.Equal(TimesheetStatus.Fixed, acceptStatus);
        }

        [Fact]
        public async void SetActualTime_ToUserTaskWithStatusNew_BadRequest()
        {
            // Arrange

            DateTime date = new DateTime(2018, 12, 5).ToUniversalTime();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 1,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void SetActualTime_ToUserTaskWithStatusNotNew_NoContent()
        {
            // Arrange
            DateTime date = new DateTime(2018, 12, 5).ToUniversalTime();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = "message"
            });

            // Act
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 1,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void SetActualTime_ForTomorrowDate_BadRequest()
        {
            // Arrange
            Guid userId = Users.Tester.Id;
            const int futureDaysCount = 1;
            DateTime date = DateTime.UtcNow.AddDays(futureDaysCount);
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = 10,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = 10,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact(Skip = "Сейчас этот код закоменчен")]
        public async void SetActualTime_HoursMoreThenPlanned_BadRequest()
        {
            // Arrange
            int plannedHours = 8;
            int actualHoursMoreThenPlanned = plannedHours + 1;

            Guid userId = Users.Tester.Id;
            DateTime date = DateTime.UtcNow;

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = plannedHours,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = actualHoursMoreThenPlanned,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact(Skip = "Сейчас этот код закоменчен")]
        public async void SetActualTime_PlannedHoursZero_BadRequest()
        {
            // Arrange
            int plannedHours = 0;
            int actualHours = 5;

            Guid userId = Users.Tester.Id;
            DateTime date = DateTime.UtcNow;

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = userTaskId,
                Minutes = plannedHours,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = actualHours,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact(Skip = "Сейчас этот код закоменчен")]
        public async void SetActualTime_PlannedHoursNotSet_BadRequest()
        {
            // Arrange
            int actualHours = 5;

            Guid userId = Users.Tester.Id;
            DateTime date = DateTime.UtcNow;
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            Guid userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = markTask.Id,
                Status = UserTaskStatus.InProgress,
                Message = null
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = markTask.Id,
                UserTaskId = userTaskId,
                Minutes = actualHours,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void ToServiceTask_WithSetPlannedTime_NoContent()
        {
            // Arrange
            int plannedTime = 5;
            int actualTime = 3;
            DateTime date = DateTime.UtcNow;
            Guid serviceTaskId = await api.ServiceTasks.CreateServiceTask().Id();

            await api.UserTasks.AttachUserToTask(userId, serviceTaskId);

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = null,
                Minutes = plannedTime,
                TaskId = serviceTaskId,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = serviceTaskId,
                UserTaskId = null,
                Minutes = actualTime,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void ToServiceTask_WithoutSetPlannedTime_NoContent()
        {
            // Arrange
            int actualTime = 3;
            DateTime date = DateTime.UtcNow;
            Guid serviceTaskId = await api.ServiceTasks.CreateServiceTask().Id();

            await api.UserTasks.AttachUserToTask(userId, serviceTaskId);

            // Act
            var response = await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = serviceTaskId,
                UserTaskId = null,
                Minutes = actualTime,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.NoContent(response);
        }
    }
}
