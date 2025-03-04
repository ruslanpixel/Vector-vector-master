using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class TaskCheckListsTests : BaseTests
    {
        public TaskCheckListsTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task AllChecksSetByAllInspectors_TasksStatusDone_IterationFinished()
        {
            // Arrange
            Guid userId = Users.Tester.Id;

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
          
            Guid teamId = await api.CreateTeamWithUsers(userId);
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });

            var checkList = ModelFactory.Create<CheckListModel>();
            await api.Marks.SetCheckList(markId, checkList);
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();
            Guid markTaskId = await api.MarkTasks.CreateMarkTask(stageMarkId).Id();
            await api.UserTasks.AttachUserToTask(userId, markTaskId);
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InProgress, message: null);

            // Act
            await api.UserTasks.ChangeUserTaskStatus(markTaskId, UserTaskStatus.InReview, message: null);

            var iterations = await api.Tasks.GetIterations(markTaskId).Value();

            Guid activeIterationId = iterations.First(it => it.ActiveStatus == IterationActiveStatus.Actived).Id;

            IterationModel activeIteration = await api.Iterations.GetIterationById(activeIterationId).Value();

            await api.Iterations.SetCheckListItem(activeIterationId, 0, true);
            await api.Iterations.SetCheckListItem(activeIterationId, 1, true);
            await api.Iterations.SetApprovingStatus(activeIterationId, IterationApprovingStatus.Approve);

            await api.Iterations.SetCheckListItem(activeIterationId, 0, true);
            await api.Iterations.SetCheckListItem(activeIterationId, 1, true);
            await api.Iterations.SetApprovingStatus(activeIterationId, IterationApprovingStatus.Approve);

            // Assert
            var resultStatus = await api.UserTasks.GetUserTaskStatus(markTaskId, userId).Value();
            IterationModel iteration = await api.Iterations.GetIterationById(activeIterationId).Value();

            Assert.Equal(UserTaskStatus.Done, resultStatus.Status);
            Assert.Equal(IterationActiveStatus.Finished, iteration.ActiveStatus);
        }
    }
}
