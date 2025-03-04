using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.MarkTasks
{
    public sealed class DeleteMarkTaskTests : BaseTests
    {
        public DeleteMarkTaskTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task CannotDeleteMarkTaskWithChangedUser()
        {
            // Arrange 
            var teamId = await api.CreateTeamWithUsers(Users.Tester.Id, Users.Employee1.Id);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, Users.Tester.Id);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();

            var markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            await api.UserTasks.AttachUserToTask(Users.Tester, markTask);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.Paused, message: "anyMessage");
            await api.UserTasks.ChangeAttachedUser(Users.Employee1.Id, markTask.Id);
            await api.UserTasks.DetachUserFromTask(Users.Employee1, markTask);

            // Act
            ActStarted();
            var response = await api.Tasks.DeleteTask(markTask.Id);

            // Assert
            response.BadRequest(StageTask.CannotDeleteNonEmptyTask);
        }
    }
}
