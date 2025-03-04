using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.UserTasks
{
    public sealed class AttachDetachUsersInTaskTests : BaseTests
    {
        private Guid userId;

        private Guid projectId;
        private Guid stageId;
        private Guid taskId;

        public AttachDetachUsersInTaskTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Tester.Id;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();

            Guid teamId = await api.CreateTeamWithUsers(userId);
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });

            projectId = await api.Projects.CreateProject(counterpartyId).Id();
            stageId = await api.Stages.CreateStage(projectId).Id();
            var stageMark = await api.Stages.CreateStageMark(stageId, mark.Id).Value();

            taskId = await api.MarkTasks.CreateMarkTask(stageMark.Id).Id();
        }

        [Fact]
        public async Task AttachUserToTask()
        {
            // Arrange

            // Act
            var response = await api.UserTasks.AttachUserToTask(userId, taskId);

            // Assert
            ResponseAssert.Ok(response);
            Assert.NotEqual(Guid.Empty, response.Value);
        }

        [Fact]
        public async Task AttachUserToTask_ManyUsers_BadRequest()
        {
            // Arrange
            Guid anotherUserId = Users.Employee1.Id;

            await api.UserTasks.AttachUserToTask(userId, taskId);

            // Act
            ActStarted();
            var response = await api.UserTasks.AttachUserToTask(anotherUserId, taskId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task DetachUserFromTask()
        {
            // Arrange

            await api.UserTasks.AttachUserToTask(userId, taskId);

            // Act
            var response = await api.UserTasks.DetachUserFromTask(userId, taskId);

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async Task AttachUserToTask_AfterDetach_UserAttached()
        {
            // Arrange
            await api.UserTasks.AttachUserToTask(userId, taskId);
            await api.UserTasks.DetachUserFromTask(userId, taskId);

            // Act
            var response = await api.UserTasks.AttachUserToTask(userId, taskId);

            // Assert
            ResponseAssert.Ok(response);
        }

        [Fact]
        public async Task AttachUserToServiceTask_ManyUsers_Attached()
        {
            // Arrange
            Guid anotherUserId = Users.Employee1.Id;

            Guid serviceTaskId = await api.ServiceTasks.CreateServiceTask().Id();
            await api.UserTasks.AttachUserToTask(userId, serviceTaskId);

            // Act
            var response = await api.UserTasks.AttachUserToTask(anotherUserId, serviceTaskId);

            // Assert
            ResponseAssert.Ok(response);
        }
    }
}
