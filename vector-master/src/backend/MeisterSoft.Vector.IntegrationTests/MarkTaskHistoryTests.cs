using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.IterationComments;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public sealed class MarkTaskHistoryTests : BaseTests
    {
        private const string anyMassage = "any messsage";
        private const string iterationCommentText = "trololo";

        private Guid currentUserId;
        private TaskModel markTask;

        public MarkTaskHistoryTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            currentUserId = Users.Tester.Id;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var team = await api.Teams.CreateTeam().Value();
            await api.Teams.UpdateUsersInTeam(team.Id, new[] { currentUserId, Users.Employee1.Id, Users.Employee2.Id });
            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { team.Id });
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, currentUserId);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();

            markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
        }

        [Fact]
        public async Task ChangeMarkTaskName_OnlyExpectedHistoryItemAdded()
        {
            // Arrange

            // Act
            var (updatedMarkTask, dateBeforeAct, dateAfterAct) = await MakeAct(markTask, async mt =>
            {
                mt.Name = "UPDATE: " + mt.Name;
                await api.Tasks.UpdateTask(markTask.Id, mt);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                expectedCreatedById: currentUserId,
                dateBeforeAct: dateBeforeAct,
                dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<NameChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.NameChanged, historyItem.Type);
            Assert.Equal(markTask.Name, data.OldName);
            Assert.Equal(updatedMarkTask.Name, data.NewName);
        }

        [Fact]
        public async Task ChangeMarkTaskDescription_OnlyExpectedHistoryItemAdded()
        {
            // Arrange

            // Act
            var (updatedMarkTask, dateBeforeAct, dateAfterAct) = await MakeAct(markTask, async mt =>
            {
                mt.Description = "UPDATE: " + mt.Description;
                await api.Tasks.UpdateTask(markTask.Id, mt);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                       expectedCreatedById: currentUserId,
                       dateBeforeAct: dateBeforeAct,
                       dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<DescriptionChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.DescriptionChanged, historyItem.Type);
            Assert.Equal(markTask.Description, data.OldDescription);
            Assert.Equal(updatedMarkTask.Description, data.NewDescription);
        }

        [Fact]
        public async Task ChangeStartDateOfPeriod_OnlyExpectedHistoryItemAdded()
        {
            // Arrange

            // Act
            var (updatedMarkTask, dateBeforeAct, dateAfterAct) = await MakeAct(markTask, async mt =>
            {
                mt.StartDate = mt.StartDate.Value.AddDays(+1);
                await api.Tasks.UpdateTask(markTask.Id, mt);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                       expectedCreatedById: currentUserId,
                       dateBeforeAct: dateBeforeAct,
                       dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<PeriodChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.PeriodChanged, historyItem.Type);
            Assert.Equal(markTask.StartDate, data.OldPeriod.Start);
            Assert.Equal(markTask.EndDate, data.OldPeriod.End);
            Assert.Equal(updatedMarkTask.StartDate, data.NewPeriod.Start);
            Assert.Equal(updatedMarkTask.EndDate, data.NewPeriod.End);
        }

        [Fact]
        public async Task ChangeEndDateOfPeriod_OnlyExpectedHistoryItemAdded()
        {
            // Arrange

            // Act
            var (updatedMarkTask, dateBeforeAct, dateAfterAct) = await MakeAct(markTask, async mt =>
            {
                mt.EndDate = mt.EndDate.Value.AddDays(-1);
                await api.Tasks.UpdateTask(markTask.Id, mt);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<PeriodChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.PeriodChanged, historyItem.Type);
            Assert.Equal(markTask.StartDate, data.OldPeriod.Start);
            Assert.Equal(markTask.EndDate, data.OldPeriod.End);
            Assert.Equal(updatedMarkTask.StartDate, data.NewPeriod.Start);
            Assert.Equal(updatedMarkTask.EndDate, data.NewPeriod.End);
        }

        //todo: сдедлать для другово пользователя ?
        [Fact]
        public async Task AttachUserToTask_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            // Act
            Guid userTaskId = default(Guid);
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserAttachedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserAttached, historyItem.Type);
            Assert.Equal(performerId, data.NewPerformerId);
            Assert.Equal(userTaskId, data.UserTaskId);
        }

        [Fact]
        public async Task DetachUserFromTask_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            Guid userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.UserTasks.DetachUserFromTask(performerId, markTask.Id);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserDetachedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserDetached, historyItem.Type);
            Assert.Equal(performerId, data.OldPerformerId);
            Assert.Equal(userTaskId, data.UserTaskId);
        }

        [Fact]
        public async Task ChangeAttachedUserOnTask_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var oldPerformerId = Users.Employee1.Id;
            var newPerformerId = Users.Employee2.Id;

            Guid oldUserTaskId = await api.UserTasks.AttachUserToTask(oldPerformerId, markTask.Id).Value();

            await api.Auth.Login(Users.Employee1);

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.Paused, message: anyMassage);

            await api.Auth.Login(Users.Tester);

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.UserTasks.ChangeAttachedUser(newPerformerId, markTask.Id);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserChangedOnTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserChanged, historyItem.Type);
            Assert.Equal(oldPerformerId, data.OldPerformerId);
            Assert.Equal(newPerformerId, data.NewPerformerId);
            Assert.Equal(oldUserTaskId, data.OldUserTaskId);
            //Assert.Equal(newUserTaskId, data.NewUserTaskId); //todo: возвращать 
        }

        [Fact]
        public async Task StatusChanged_FromStartedToInProgress_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            Guid userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserTaskStatusChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserTaskStatusChanged, historyItem.Type);
            Assert.Equal(UserTaskStatus.New, data.OldStatus);
            Assert.Equal(UserTaskStatus.InProgress, data.NewStatus);
            Assert.Null(data.Message);
            Assert.False(data.IsAutoChange);
            Assert.Equal(performerId, data.PerformerId);
        }

        //todo: добавить тест на AutoChange = true
        [Fact]
        public async Task StatusChanged_FromInProgressToPaused_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            Guid userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.Paused, message: anyMassage);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserTaskStatusChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserTaskStatusChanged, historyItem.Type);
            Assert.Equal(UserTaskStatus.InProgress, data.OldStatus);
            Assert.Equal(UserTaskStatus.Paused, data.NewStatus);
            Assert.Equal(anyMassage, data.Message);
            Assert.False(data.IsAutoChange);
            Assert.Equal(performerId, data.PerformerId);
        }

        [Fact]
        public async Task StatusChanged_FromInProgressToInReview_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            Guid userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InReview, message: null);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserTaskStatusChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserTaskStatusChanged, historyItem.Type);
            Assert.Equal(UserTaskStatus.InProgress, data.OldStatus);
            Assert.Equal(UserTaskStatus.InReview, data.NewStatus);
            Assert.Null(data.Message);
            Assert.False(data.IsAutoChange);
            Assert.Equal(performerId, data.PerformerId);
        }

        [Fact]
        public async Task StatusChanged_FromInReviewToDecline_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            Guid userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InReview, message: null);
            var iterations = await api.Tasks.GetIterations(markTask.Id).Value();
            var iteration = iterations.First();
            await api.IterationComments.CreateIterationComment(new CreateIterationCommentModel
            {
                IterationId = iteration.Id,
                Text = iterationCommentText
            });
            await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Decline);
            await api.IterationComments.CreateIterationComment(new CreateIterationCommentModel
            {
                IterationId = iteration.Id,
                Text = iterationCommentText
            });

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Decline);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserTaskStatusChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserTaskStatusChanged, historyItem.Type);
            Assert.Equal(UserTaskStatus.InReview, data.OldStatus);
            Assert.Equal(UserTaskStatus.Decline, data.NewStatus);
            Assert.Null(data.Message);
            Assert.True(data.IsAutoChange);
            Assert.Equal(performerId, data.PerformerId);
        }

        [Fact]
        public async Task StatusChanged_FromDeclineToInReview_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            Guid userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InReview, message: null);
            var iterations = await api.Tasks.GetIterations(markTask.Id).Value();
            var iteration = iterations.First();
            await api.IterationComments.CreateIterationComment(new CreateIterationCommentModel
            {
                IterationId = iteration.Id,
                Text = iterationCommentText
            });
            await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Decline);
            await api.IterationComments.CreateIterationComment(new CreateIterationCommentModel
            {
                IterationId = iteration.Id,
                Text = iterationCommentText
            });
            await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Decline);

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InReview, message: null);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserTaskStatusChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserTaskStatusChanged, historyItem.Type);
            Assert.Equal(UserTaskStatus.Decline, data.OldStatus);
            Assert.Equal(UserTaskStatus.InReview, data.NewStatus);
            Assert.Null(data.Message);
            Assert.False(data.IsAutoChange);
            Assert.Equal(performerId, data.PerformerId);
        }

        [Fact]
        public async Task StatusChanged_FromInReviewToDone_OnlyExpectedHistoryItemAdded()
        {
            // Arrange
            var performerId = currentUserId;

            Guid userTaskId = await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InReview, message: null);
            var iterations = await api.Tasks.GetIterations(markTask.Id).Value();
            var iteration = iterations.First();
            await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Approve);

            // Act
            var (dateBeforeAct, dateAfterAct) = await MakeAct(async () =>
            {
                await api.Iterations.SetApprovingStatus(iteration.Id, IterationApprovingStatus.Approve);
            });

            // Assert
            var historyItem = await GetItemAndVerifySingleCount(
                     expectedCreatedById: currentUserId,
                     dateBeforeAct: dateBeforeAct,
                     dateAfterAct: dateAfterAct);

            var data = historyItem.GetData<UserTaskStatusChangedTaskHistoryItemData>();

            Assert.Equal(TaskHistoryItemType.UserTaskStatusChanged, historyItem.Type);
            Assert.Equal(UserTaskStatus.InReview, data.OldStatus);
            Assert.Equal(UserTaskStatus.Done, data.NewStatus);
            Assert.Null(data.Message);
            Assert.True(data.IsAutoChange);
            Assert.Equal(performerId, data.PerformerId);
        }

        [Fact]
        public async Task GetTaskHistory_OrderedByDateDesending()
        {
            // Arrange
            var performerId = currentUserId;

            // Act
            var (updatedMarkTask, dateBeforeAct, dateAfterAct) = await MakeAct(markTask, async mt =>
            {
                mt.StartDate = mt.StartDate.Value.AddDays(+1);
                await api.Tasks.UpdateTask(markTask.Id, mt);

                await api.UserTasks.AttachUserToTask(performerId, markTask.Id).Value();

                await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InProgress, message: null);
                await api.UserTasks.ChangeUserTaskStatus(markTask.Id, UserTaskStatus.InReview, message: null);
            });

            // Assert
            var historyItems = await GetItems(
              expectedCreatedById: currentUserId,
              dateBeforeAct: dateBeforeAct,
              dateAfterAct: dateAfterAct,
              expectedCount: 4);

            var expectedOrder = historyItems
                .Select(item => item.Date)
                .OrderByDescending(d => d)
                .ToArray();

            var actualOrder = historyItems
                .Select(item => item.Date)
                .ToArray();

            Assert.Equal(expectedOrder, actualOrder);

        }

        private async Task<(
            CreateStageTaskModel updatedMarkTask,
            DateTimeOffset dateBeforeAct,
            DateTimeOffset dateAfterAct)>
        MakeAct(TaskModel markTask, Func<CreateStageTaskModel, Task> changeAction)
        {
            var markTaskToUpdate = markTask.ToUpdate();

            var dateBeforeAct = DateTimeOffset.UtcNow;

            await changeAction.Invoke(markTaskToUpdate);

            var dateAfterAct = DateTimeOffset.UtcNow;

            return (markTaskToUpdate, dateBeforeAct, dateAfterAct);
        }

        private async Task<(
            DateTimeOffset dateBeforeAct,
            DateTimeOffset dateAfterAct)>
        MakeAct(Func<Task> changeAction)
        {
            var dateBeforeAct = DateTimeOffset.UtcNow;

            await changeAction.Invoke();

            var dateAfterAct = DateTimeOffset.UtcNow;

            return (dateBeforeAct, dateAfterAct);
        }

        private async Task<TaskHistoryItemModel> GetItemAndVerifySingleCount(
            Guid expectedCreatedById,
            DateTimeOffset dateBeforeAct,
            DateTimeOffset dateAfterAct)
        {
            var items = await GetItems(expectedCreatedById, dateBeforeAct, dateAfterAct);

            Assert.Single(items);

            return items
                .First();
        }

        private async Task<TaskHistoryItemModel[]> GetItems(
           Guid expectedCreatedById,
           DateTimeOffset dateBeforeAct,
           DateTimeOffset dateAfterAct,
           int? expectedCount = null)
        {
            var response = await ResponseWaiter.GetWaitRespose(
                action: async () => await api.Tasks.GetTaskHistory(markTask.Id),
                continuationCondition: reponse =>
                {
                    if (reponse.Value.Any())
                        return false;

                    var historyItem = reponse.Value
                        .FirstOrDefault(GetExpectedItem);

                    if (historyItem == null)
                        return false;

                    return true;
                });

            var historyItems = await api.Tasks.GetTaskHistory(markTask.Id).Value();

            var distinctedItems = historyItems
                .Where(GetExpectedItem)
                .ToArray();

            if (expectedCount.HasValue)
                Assert.Equal(expectedCount.Value, distinctedItems.Count());

            return distinctedItems;

            bool GetExpectedItem(TaskHistoryItemModel item) =>
                   item.CreatedById == expectedCreatedById
                && item.Date >= dateBeforeAct && item.Date <= dateAfterAct;
        }
    }
}
