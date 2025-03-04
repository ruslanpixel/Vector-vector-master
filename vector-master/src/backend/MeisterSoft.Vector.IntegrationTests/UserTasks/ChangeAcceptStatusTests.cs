using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.DateComments;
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
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.UserTasks
{
    public sealed class ChangeAcceptStatusTests : BaseTests
    {
        private readonly Guid userId;
        private readonly DateTime date;

        private FolderModel folder;
        private MarkModel mark;

        public ChangeAcceptStatusTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Tester.Id;
            date = data.date_2018dec5;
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
        public async void Accept_ForTaskAfterSetPlannedAndSetActual_AcceptStatusChanged()
        {
            // Arrange


            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = null,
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
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Minutes = 2,
                UserId = userId,
                Days = new[] { date }
            });

            await api.DateComments.CreateComment(new CreateDateCommentModel
            {
                UserTaskId = userTaskId,
                Date = date,
                Text = "Comment1"
            });
            await api.DateComments.CreateComment(new CreateDateCommentModel
            {
                UserTaskId = userTaskId,
                Date = date,
                Text = "Comment2"
            });

            // Act
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = TimesheetStatus.Accepted,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            var dates = await api.Tasks.GetDates(markTask.Id).Value();

            var acceptStatus = dates.Dates.First(dateModel => dateModel.Date == date).Status;
            Assert.Equal(TimesheetStatus.Accepted, acceptStatus);
        }

        [Fact]
        public async void Decline_ForTaskAfterSetPlannedAndSetActual_AcceptStatusChanged()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            TaskModel markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = null,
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
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Minutes = 2,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = Domain.Entities.TimesheetStatus.Declined,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            var dates = await api.Tasks.GetDates(markTask.Id).Value();

            var acceptStatus = dates.Dates.First(dateModel => dateModel.Date == date).Status;
            Assert.Equal(TimesheetStatus.Declined, acceptStatus);
        }

        [Fact]
        public async void Accept_ForTaskWithoutSetPlannedAndSetActual_AcceptStatusChanged()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            TaskModel markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            // Act
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = TimesheetStatus.Accepted,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            var dates = await api.Tasks.GetDates(markTask.Id).Value();

            var acceptStatus = dates.Dates.First(dateModel => dateModel.Date == date).Status;
            Assert.Equal(TimesheetStatus.Accepted, acceptStatus);
        }

        [Fact]
        public async void Decline_ForTaskWithouSetPlannedAndSetActual_AcceptStatusChanged()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            TaskModel markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = TimesheetStatus.Declined,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            var dates = await api.Tasks.GetDates(markTask.Id).Value();

            // Assert
            var acceptStatus = dates.Dates.First(dateModel => dateModel.Date == date).Status;
            Assert.Equal(TimesheetStatus.Declined, acceptStatus);
        }

        [Fact]
        public async void SetNew_ForTaskAfterSetPlannedAndSetActualAndSetAccept_AcceptStatusChanged()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            TaskModel markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = null,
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
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Minutes = 2,
                UserId = userId,
                Days = new[] { date }
            });

            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = Domain.Entities.TimesheetStatus.Accepted,
                UserId = userId,
                Days = new[] { date }
            });

            //Act
            await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = Domain.Entities.TimesheetStatus.New,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            var dates = await api.Tasks.GetDates(markTask.Id).Value();

            var acceptStatus = dates.Dates.First(dateModel => dateModel.Date == date).Status;
            Assert.Equal(TimesheetStatus.New, acceptStatus);
        }

        [Fact]
        public async void Accept_ForTomorrowDate_BadRequest()
        {
            // Arrange
            Guid userId = Users.Tester.Id;
            const int futureDaysCount = 1;
            DateTime date = DateTime.UtcNow.AddDays(futureDaysCount);

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            TaskModel markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = null,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = Domain.Entities.TimesheetStatus.Accepted,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void Decline_ForTomorrowDate_BadRequest()
        {
            // Arrange
            Guid userId = Users.Tester.Id;
            const int futureDaysCount = 1;
            DateTime date = DateTime.UtcNow.AddDays(futureDaysCount);

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, userId);
            var stage = await api.Stages.CreateStage(project.Id).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            TaskModel markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = null,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = Domain.Entities.TimesheetStatus.Declined,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }


        [Fact]
        public async void SetNew_ForTomorrowDate_BadRequest()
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

            var userTaskId = await api.UserTasks.AttachUserToTask(userId, markTask.Id).Value();

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = null,
                Minutes = 3,
                TaskId = markTask.Id,
                UserId = userId,
                Days = new[] { date }
            });

            // Act
            ActStarted();
            var response = await api.UserTasks.SetMultipleStatus(new MultipleStatusModel
            {
                UserTaskId = userTaskId,
                TaskId = markTask.Id,
                Status = Domain.Entities.TimesheetStatus.New,
                UserId = userId,
                Days = new[] { date }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }
    }
}
