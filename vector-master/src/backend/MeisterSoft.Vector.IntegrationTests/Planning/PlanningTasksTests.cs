using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Planning
{
    public sealed class PlanningTasksTests : BaseTests
    {
        private readonly TestUser main;
        private readonly TestUser employee1;
        private readonly TestUser employee2;

        private TaskModel markTask;

        public PlanningTasksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            main = Users.Tester;
            employee1 = Users.Employee1;
            employee2 = Users.Employee2;
        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(main);

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();

            var teamId = await api.CreateTeamWithUsers(main.Id, employee1.Id, employee2.Id);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, main.Id);
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage, mark).Value();

            markTask = await api.MarkTasks.CreateMarkTask(stageMark).Value();
        }

        [Fact]
        public async Task TaskNeverHadPerformers_TaskContainsAndPerformerNotSetAndHasNewStatus()
        {
            // Arrange 

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskContains(markTask, out var existentTask);
            existentTask.HasStatus(UserTaskStatus.New);
        }

        [Fact]
        public async Task TaskHasActivePerformer_TaskContainsAndPerformerSetAndHasNewStatus()
        {
            // Arrange 
            var performer = employee1;

            await api.UserTasks.AttachUserToTask(performer, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskContains(markTask, out var existentTask);
            existentTask.HasPerformer(performer);
            existentTask.HasStatus(UserTaskStatus.New);
        }

        [Fact]
        public async Task TaskHasDetachedPerformer_TaskContainsAndPerformerNotSetAndHasNewStatusAndSingleContains()
        {
            // Arrange 
            var performer = employee1;

            await api.UserTasks.AttachUserToTask(performer, markTask);
            await api.UserTasks.DetachUserFromTask(performer, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskSingleContains(markTask, out var existentTask);
            existentTask.DoesNotHasPerformer();
            existentTask.HasStatus(UserTaskStatus.New);
        }

        [Fact]
        public async Task TaskHasActiveAndDetachedSomePerformer_TaskContainsAndPerformerSetAndHasNewStatusAndSingleContains()
        {
            // Arrange 
            var performer = employee1;

            await api.UserTasks.AttachUserToTask(performer, markTask);
            await api.UserTasks.DetachUserFromTask(performer, markTask);
            await api.UserTasks.AttachUserToTask(performer, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskSingleContains(markTask, out var existentTask);
            existentTask.HasPerformer(performer);
            existentTask.HasStatus(UserTaskStatus.New);
        }

        [Fact]
        public async Task TaskHasActiveDetachedPerformers_TaskContainsAndPerformerSetAsExpectedAndHasNewStatusAndSingleContains()
        {
            // Arrange 
            var activePerformer = employee1;
            var detachedPerformer = employee2;

            await api.UserTasks.AttachUserToTask(detachedPerformer, markTask);
            await api.UserTasks.DetachUserFromTask(detachedPerformer, markTask);
            await api.UserTasks.AttachUserToTask(activePerformer, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskSingleContains(markTask, out var existentTask);
            existentTask.HasPerformer(activePerformer);
            existentTask.HasStatus(UserTaskStatus.New);
        }

        [Fact]
        public async Task TaskHasActivePerformerAfterChange_TaskContainsAndPerformerSetAsExpectedAndHasNewStatusAndSingleContains()
        {
            // Arrange 
            var activePerformer = employee1;
            var changedPerformer = employee2;

            await api.UserTasks.AttachUserToTask(changedPerformer, markTask);

            await api.Auth.Login(changedPerformer);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.Paused, message: "anymessage");
            await api.Auth.Login(main);

            await api.UserTasks.ChangeAttachedUser(activePerformer.Id, markTask.Id);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskSingleContains(markTask, out var existentTask);
            existentTask.HasPerformer(activePerformer);
            existentTask.HasStatus(UserTaskStatus.New);
        }

        [Fact]
        public async Task TaskHasDetachedPerformerAfterChange_TaskContainsAndPerformerNotSetAndHasNewStatusAndSingleContains()
        {
            // Arrange 
            var activePerformer = employee1;
            var changedPerformer = employee2;

            await api.UserTasks.AttachUserToTask(changedPerformer, markTask);

            await api.Auth.Login(changedPerformer);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(markTask, UserTaskStatus.Paused, message: "anymessage");
            await api.Auth.Login(main);

            await api.UserTasks.ChangeAttachedUser(activePerformer.Id, markTask.Id);
            await api.UserTasks.DetachUserFromTask(activePerformer, markTask);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskSingleContains(markTask, out var existentTask);
            existentTask.DoesNotHasPerformer();
            existentTask.HasStatus(UserTaskStatus.New);
        }

        [Fact]
        public async Task TaskIsDeleted_TaskDoesNotContains()
        {
            // Arrange 
            var activePerformer = employee1;
            var changedPerformer = employee2;

            await api.Tasks.DeleteTask(markTask.Id);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskDoesNotContains(markTask);
        }

        [Fact]
        public async Task TaskIsDeletedWithDetachedPerformer_TaskDoesNotContains()
        {
            // Arrange 
            var performer = employee1;

            await api.UserTasks.AttachUserToTask(performer, markTask);
            await api.UserTasks.DetachUserFromTask(performer, markTask);

            await api.Tasks.DeleteTask(markTask.Id);

            // Act
            var planningData = await api.Planning.GetPlanning().Value();

            // Assert
            planningData.Legend.TaskDoesNotContains(markTask);
        }
    }
}
