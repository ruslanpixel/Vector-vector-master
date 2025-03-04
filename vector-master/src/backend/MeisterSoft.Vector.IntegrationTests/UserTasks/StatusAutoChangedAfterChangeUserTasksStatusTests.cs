using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.UserTasks
{
    public class StatusAutoChangedAfterChangeUserTasksStatusTests : StatusAutoChangedBaseTests
    {
        public StatusAutoChangedAfterChangeUserTasksStatusTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void AllStatusesNew_SetInProgress_OnlyItUserTasksStatusChanged()
        {
            // Arrange

            // Act
            await ChangeStatus(firstTaskId, UserTaskStatus.InProgress);

            // Assert
            Dictionary<Guid, UserTaskStatus> statusesByTaskId = await GetStatusesByTaskIds(taskIds, serviceTaskId);

            Assert.Equal(UserTaskStatus.InProgress, statusesByTaskId[firstTaskId]);
            Assert.Equal(UserTaskStatus.New, statusesByTaskId[secondTaskId]);
            Assert.Equal(UserTaskStatus.New, statusesByTaskId[serviceTaskId]);
        }

        [Fact]
        public async void SetStatusInProgressFromNew_FirstTaskHasStatusInProgress_TaskStatusChangedAndFirstTaskStausNotAutoChanged()
        {
            // Arrange
            await ChangeStatus(firstTaskId, UserTaskStatus.InProgress);

            // Act
            await ChangeStatus(secondTaskId, UserTaskStatus.InProgress);

            // Assert
            Dictionary<Guid, UserTaskStatus> statusesByTaskId = await GetStatusesByTaskIds(taskIds, serviceTaskId);

            Assert.Equal(UserTaskStatus.InProgress, statusesByTaskId[secondTaskId]);
            Assert.Equal(UserTaskStatus.InProgress, statusesByTaskId[firstTaskId]);
            Assert.Equal(UserTaskStatus.New, statusesByTaskId[serviceTaskId]);
        }

        [Fact]
        public async void SetStatusInProgressFromPaused_FirstTaskHasStatusInProgress_TaskStatusChangedAndFirstTaskStausAutoChanged()
        {
            // Arrange
            await ChangeStatus(firstTaskId, UserTaskStatus.InProgress);
            await ChangeStatus(firstTaskId, UserTaskStatus.Paused);

            // Act
            await ChangeStatus(secondTaskId, UserTaskStatus.InProgress);

            // Assert
            Dictionary<Guid, UserTaskStatus> statusesByTaskId = await GetStatusesByTaskIds(taskIds, serviceTaskId);

            Assert.Equal(UserTaskStatus.InProgress, statusesByTaskId[secondTaskId]);
            Assert.Equal(UserTaskStatus.Paused, statusesByTaskId[firstTaskId]);
            Assert.Equal(UserTaskStatus.New, statusesByTaskId[serviceTaskId]);
        }

        [Fact]
        public async void SetStatusInProgress_FirstTaskHasStatusInReview_FirstTaskStatusNotChanged()
        {
            // Arrange
            await ChangeStatus(firstTaskId, UserTaskStatus.InProgress);
            await ChangeStatus(firstTaskId, UserTaskStatus.InReview);

            // Act
            await ChangeStatus(secondTaskId, UserTaskStatus.InProgress);

            // Assert
            Dictionary<Guid, UserTaskStatus> statusesByTaskId = await GetStatusesByTaskIds(taskIds, serviceTaskId);

            Assert.Equal(UserTaskStatus.InProgress, statusesByTaskId[secondTaskId]);
            Assert.Equal(UserTaskStatus.InReview, statusesByTaskId[firstTaskId]);
            Assert.Equal(UserTaskStatus.New, statusesByTaskId[serviceTaskId]);
        }

        //todo: добавить тесты на то что автоматическое проставление статуса не влияет на других пользователей        
    }
}
