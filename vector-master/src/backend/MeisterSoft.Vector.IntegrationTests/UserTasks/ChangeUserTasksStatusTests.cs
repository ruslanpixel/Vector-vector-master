using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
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
    //todo: добвить негативные тесты
    public class ChangeUserTasksStatusTests : BaseTests
    {
        private const string normalMessage = "message";
        private const string nullMessage = null;
        private const string emptyMessage = "";
        private const string whitespaceMessage = "  ";

        private Guid stageId;
        private Guid taskId;
        private Guid stageMarkId;

        public ChangeUserTasksStatusTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();

            Guid teamId = await api.CreateTeamWithUsers(Users.Tester.Id);
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();

            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            stageId = await api.Stages.CreateStage(projectId).Id();
            stageMarkId = await api.Stages.CreateStageMark(stageId, mark.Id).Id();
            taskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            await api.UserTasks.AttachUserToTask(Users.Tester.Id, taskId);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                Minutes = 3,
                TaskId = taskId,
                UserId = Users.Tester.Id,
                Date = new DateTime(2018, 12, 5)
            });
        }

        //---Positive--------------------------------------------------------------------------------------------------

        [Fact]
        public async void FromNewToInProgress_NoContentAndStatusChanged()
        {
            // Arrange
            UserTaskStatus newStatus = UserTaskStatus.InProgress;

            // Act
            var response = await ChangeStatus(newStatus);

            // Assert
            ResponseAssert.NoContent(response);
            await StatusChanged(newStatus);
        }

        [Fact]
        public async void FromInProgressToDone_NoContentAndStatusChanged()
        {
            // Arrange
            UserTaskStatus newStatus = UserTaskStatus.Done;

            await ChangeStatus(UserTaskStatus.InProgress);

            // Act
            var response = await ChangeStatus(newStatus);

            // Assert
            ResponseAssert.NoContent(response);
            await StatusChanged(newStatus);
        }

        [Fact]
        public async void FromInProgressToPaused_NormalMessage_NoContentAndStatusChanged()
        {
            // Arrange
            UserTaskStatus newStatus = UserTaskStatus.Paused;

            await ChangeStatus(UserTaskStatus.InProgress);

            // Act
            var response = await ChangeStatus(newStatus, normalMessage);

            // Assert
            ResponseAssert.NoContent(response);
            await StatusChanged(newStatus);
        }

        [Fact]
        public async void FromInProgressToPaused_MessageNull_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);

            // Act
            ActStarted();
            var response = await ChangeStatus(UserTaskStatus.Paused, nullMessage);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromInProgressToPaused_MessageEmpty_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);

            // Act
            ActStarted();
            var response = await ChangeStatus(UserTaskStatus.Paused, emptyMessage);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromInProgressToPaused_MessageWhitespace_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);

            // Act
            ActStarted();
            var response = await ChangeStatus(UserTaskStatus.Paused, whitespaceMessage);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromPausedToInProgress_NoContentAndStatusChanged()
        {
            // Arrange
            UserTaskStatus newStatus = UserTaskStatus.InProgress;

            await ChangeStatus(UserTaskStatus.InProgress);
            await ChangeStatus(UserTaskStatus.Paused, normalMessage);

            // Act
            Response response = await ChangeStatus(newStatus);

            // Assert
            ResponseAssert.NoContent(response);
            await StatusChanged(newStatus);
        }

        //---Negative--------------------------------------------------------------------------------------------------

        [Fact]
        public async void FromInProgressToNew_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);

            // Act
            ActStarted();
            Response response = await ChangeStatus(UserTaskStatus.New);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromPausedToNew_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);
            await ChangeStatus(UserTaskStatus.Paused, message: "anyMessage");

            // Act
            ActStarted();
            Response response = await ChangeStatus(UserTaskStatus.New);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromDoneToNew_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);
            await ChangeStatusFromInProgressToDone();

            // Act
            ActStarted();
            Response response = await ChangeStatus(UserTaskStatus.New);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromDoneToInProgress_NoContentAndStatusChanged()
        {
            // Arrange
            var newStatus = UserTaskStatus.InProgress;
            await ChangeStatus(UserTaskStatus.InProgress);
            await ChangeStatusFromInProgressToDone();

            // Act
            Response response = await ChangeStatus(newStatus);

            // Assert
            ResponseAssert.NoContent(response);
            await StatusChanged(newStatus);
        }

        [Fact]
        public async void FromDoneToPaused_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);
            await ChangeStatusFromInProgressToDone();

            // Act
            ActStarted();
            Response response = await ChangeStatus(UserTaskStatus.Paused);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromPauesedToNew_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);
            await ChangeStatus(UserTaskStatus.Paused, normalMessage);

            // Act
            ActStarted();
            Response response = await ChangeStatus(UserTaskStatus.New);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void FromPauesedToDone_BadRequest()
        {
            // Arrange
            await ChangeStatus(UserTaskStatus.InProgress);
            await ChangeStatus(UserTaskStatus.Paused, normalMessage);

            // Act
            ActStarted();
            Response response = await ChangeStatus(UserTaskStatus.Done);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        //---Other-----------------------------------------------------------------------------------------------------

        [Fact]
        public async void NonexistentTaskId_NotFound()
        {
            // Arrange
            Guid nonexistentTaskId = Guid.NewGuid();

            // Act
            ActStarted();
            Response response = await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = nonexistentTaskId,
                Status = UserTaskStatus.InProgress,
                Message = normalMessage
            });

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void UserNotAssinedToTask_BadRequest()
        {
            // Arrange
            Guid otherTaskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();

            // Act
            ActStarted();
            Response response = await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = otherTaskId,
                Status = UserTaskStatus.InProgress,
                Message = normalMessage
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void ToService_BadRequest()
        {
            // Arrange
            Guid serviceTaskId = await api.ServiceTasks.CreateServiceTask().Id();

            // Act
            ActStarted();
            Response response = await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = serviceTaskId,
                Status = UserTaskStatus.InProgress,
                Message = normalMessage
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        //todo: возможно в clientExtensions
        private async Task<Response> ChangeStatus(UserTaskStatus status, string message = null)
        {
            return await api.UserTasks.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = taskId,
                Status = status,
                Message = message
            });
        }

        private async Task StatusChanged(UserTaskStatus newStatus)
        {
            UserTaskStatus status =
                (await api.UserTasks.GetUserTaskStatus(taskId, Users.Tester.Id)).Value.Status;

            Assert.Equal(newStatus, status);
        }

        private async Task ChangeStatusFromInProgressToDone()
        {
            await ChangeStatus(UserTaskStatus.InReview);
            var iteration = (await api.Tasks.GetIterations(taskId)).Value.First();
            await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Approve);
            await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Approve);
            var finalStatus = await api.UserTasks.GetUserTaskStatus(taskId, Users.Tester.Id).Value();

            Assert.Equal(UserTaskStatus.Done, finalStatus.Status);
        }
    }
}
