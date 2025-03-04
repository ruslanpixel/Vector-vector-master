using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.UserTasks
{
    public class SetPlannedTimeTests : BaseTests
    {
        private Guid projectId;
        private Guid stageId;
        private Guid stageMarkId;
        private Guid taskId;

        private readonly Guid userId;
        private readonly DateTime date;
        private readonly int hours = 0;

        public SetPlannedTimeTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Employee1.Id;
            date = new DateTime(2018, 12, 5);
            hours = 0;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            Guid teamId = await api.CreateTeamWithUsers(userId);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });
            projectId = await api.Projects.CreateProject(counterpartyId).Id();
            stageId = await api.Stages.CreateStage(projectId).Id();
            stageMarkId = await api.Stages.CreateStageMark(stageId, mark.Id).Id();
            taskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            await api.UserTasks.AttachUserToTask(userId, taskId);
        }

        [Fact]
        public async void SetPlannedTime_HoursBetterZero_NoContent()
        {
            // Arrange

            // Act
            var response = await SetPlannedTime(hours: 1);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void SetPlannedTime_NoExistUser_NotFound()
        {
            // Arrange
            Guid nonexistentUserId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await SetPlannedTime(userId: nonexistentUserId);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.Code);
            Assert.Contains("NotFoundException", response.Content);
        }

        [Fact]
        public async void SetPlannedTime_NoExistTask_NotFound()
        {
            // Arrange
            Guid nonexistentTaskId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await SetPlannedTime(taskId: nonexistentTaskId);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.Code);
            Assert.Matches($"StageTask with id = '{nonexistentTaskId.ToString()}' not found.", response.Content);
        }

        [Fact]
        public async void SetPlannedTime_HoursLessZero_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await SetPlannedTime(hours: -3);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("The field Minutes must be between 0 and 1440.", response.Content);
        }

        [Fact]
        public async void SetPlannedTime_HoursEqualZero_NoContent()
        {
            // Arrange

            // Act
            var response = await SetPlannedTime(hours: 0);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void SetPlannedTime_HoursBetter24_BadRequest()
        {
            // Arrange

            // Act     
            ActStarted();
            var response = await SetPlannedTime(hours: 33);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("The field Minutes must be between 0 and 1440.", response.Content);
        }

        [Fact]
        public async void SetPlannedTimeOnDifferentTasks_HoursBetter12_BadRequest()
        {
            // Arrange
            Guid[] taskIds = new Guid[3];

            taskIds[0] = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            taskIds[1] = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            taskIds[2] = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();

            await api.UserTasks.AttachUserToTask(userId, taskIds[0]);
            await api.UserTasks.AttachUserToTask(userId, taskIds[1]);
            await api.UserTasks.AttachUserToTask(userId, taskIds[2]);

            await SetPlannedTime(taskId: taskIds[0], hours: 5);
            await SetPlannedTime(taskId: taskIds[1], hours: 5);

            // Act
            ActStarted();
            var response = await SetPlannedTime(taskIds[2], hours: 5);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Cannot set planned time more than avaliable (for all tasks).", response.Content);
        }

        [Fact]
        public async void SetPlannedTime_ResetsOnSingleTasks_NoContent()
        {
            // Arrange   
            await SetPlannedTime(hours: 10);

            // Act
            var response = await SetPlannedTime(hours: 12);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        private async Task<Response> SetPlannedTime(
            Guid? taskId = null, int? hours = null, Guid? userId = null, DateTime? date = null)
        {
            return await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                Minutes = hours * 60 ?? this.hours * 60,
                TaskId = taskId ?? this.taskId,
                UserId = userId ?? this.userId,
                Date = date ?? this.date
            });
        }
    }
}
