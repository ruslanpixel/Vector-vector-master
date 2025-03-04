using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Planning
{
    public sealed class PlanningLegend_HasChangedAndDetachedUsersTests : BaseTests
    {
        private TaskModel markTask;

        public PlanningLegend_HasChangedAndDetachedUsersTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var teamId = await api.CreateTeamWithUsers(Users.Tester.Id, Users.Employee1.Id);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, Users.Tester.Id);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();

            markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
        }

        [Fact]
        public async Task TaskHasChangedAndDetachedUser_True()
        {
            // Arrange 
            await api.UserTasks.AttachUserToTask(Users.Tester, markTask);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.Paused, message: "anyMessage");
            await api.UserTasks.ChangeAttachedUser(Users.Employee1.Id, markTask.Id);
            await api.UserTasks.DetachUserFromTask(Users.Employee1, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            var task = planningData.Legend.GetTask(markTask);

            Assert.True(task.HasChangedAndDetachedUsers);
        }

        [Fact]
        public async Task TaskHasChangedUser_False()
        {
            // Arrange 
            await api.UserTasks.AttachUserToTask(Users.Tester, markTask);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.Paused, message: "anyMessage");
            await api.UserTasks.ChangeAttachedUser(Users.Employee1.Id, markTask.Id);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            var task = planningData.Legend.GetTask(markTask);

            Assert.False(task.HasChangedAndDetachedUsers);
        }

        [Fact]
        public async Task TaskHasAttachedUser_False()
        {
            // Arrange 
            await api.UserTasks.AttachUserToTask(Users.Tester, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            var task = planningData.Legend.GetTask(markTask);

            Assert.False(task.HasChangedAndDetachedUsers);
        }

        [Fact]
        public async Task TaskHasDetachedUser_False()
        {
            // Arrange 
            await api.UserTasks.AttachUserToTask(Users.Tester, markTask);
            await api.UserTasks.DetachUserFromTask(Users.Tester, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            var task = planningData.Legend.GetTask(markTask);

            Assert.False(task.HasChangedAndDetachedUsers);
        }

        [Fact]
        public async Task EmptyTask_False()
        {
            // Arrange 

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            var task = planningData.Legend.GetTask(markTask);

            Assert.False(task.HasChangedAndDetachedUsers);
        }
    }
}
