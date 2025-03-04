using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.LaborAccounting
{
    public sealed class GetTaskCardsTests : BaseTests
    {
        private FolderModel folder;
        private MarkModel mark;
        private ProjectGetModel project;
        private StageModel stage;
        private StageMarkModel stageMark;
        private Guid teamId;

        // User actors
        private readonly TestUser teamLeader1;
        private readonly TestUser teamLeader2;
        private readonly TestUser employee1;
        private readonly TestUser employee2;

        public GetTaskCardsTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            teamLeader1 = Users.Teamleader1;
            teamLeader2 = Users.Teamleader2;
            employee1 = Users.Employee1;
            employee2 = Users.Employee2;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            teamId = await api.CreateTeamWithUsers(teamLeader1.Id, teamLeader2.Id, employee1.Id, employee2.Id);

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder, new[] { teamId }).Value();

            project = await api.Projects.CreateProject(counterpartyId).Value();
            stage = await api.Stages.CreateStage(project).Value();
            stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
        }

        [Fact]
        public async Task ByTeamLeader_SuccessfulCode()
        {
            // Arrange
            await api.Auth.Login(teamLeader1);

            // Act
            var response = await api.LaborAccounting.GetTaskCards();

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task ByEmployee_SuccessfulCode()
        {
            // Arrange
            await api.Auth.Login(employee1);

            // Act
            var response = await api.LaborAccounting.GetTaskCards();

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task WhenTasksListIsEmpty_AllStatusesExists()
        {
            // Arrange

            // Act
            var tasksByStatuses = await api.LaborAccounting.GetTaskCards().Value();

            // Assert
            foreach (var status in Enum.GetValues(typeof(UserTaskStatus)))
                Assert.Contains((UserTaskStatus)status, tasksByStatuses.Tasks.Keys);
        }

        [Fact]
        public async Task CreateTaskWithPerformer_ExistsAndAllPropertiesOfTasksEqualToExpected()
        {
            // Arrange
            var employee = employee1;
            var taskCreaterTeamLeader = teamLeader1;
            var taskAssignerTeamLeader = teamLeader2;

            await api.Auth.Login(taskCreaterTeamLeader);
            var task = await api.MarkTasks.CreateMarkTask(stageMark).Value();
            await api.Auth.Login(taskAssignerTeamLeader);
            await api.UserTasks.AttachUserToTask(new UserTaskTeamModel
            {
                TaskId = task.Id,
                UserId = employee.Id,
                TeamId = teamId
            });

            // Act
            await api.Auth.Login(employee);
            var tasksByStatuses = await api.LaborAccounting.GetTaskCards().Value();

            // Assert
            var taskCard = tasksByStatuses.Tasks[UserTaskStatus.New].FirstOrDefault();

            Assert.NotNull(taskCard);

            Assert.Equal(task.Id, taskCard.Id);
            Assert.Equal(task.Name, taskCard.Name);
            Assert.Equal(task.Description, taskCard.Description);
            Assert.Equal(task.StartDate, taskCard.Duration.Start);
            Assert.Equal(task.EndDate, taskCard.Duration.End);
            Assert.Equal(taskCreaterTeamLeader.Id, taskCard.CreatedById);
            Assert.NotEqual(default, taskCard.CreatedDate);
            Assert.Equal(taskAssignerTeamLeader.Id, taskCard.WhoAssignedId);
            Assert.NotEqual(default, taskCard.AssignedDate);
            Assert.Equal(UserTaskStatus.New, taskCard.Status);
            Assert.Equal(project.Id, taskCard.ProjectId);
            Assert.Equal(project.Name, taskCard.ProjectName);
            Assert.Equal(mark.Id, taskCard.MarkId);
            Assert.Equal(stageMark.Id, taskCard.StageMarkId);
            Assert.Equal(project.Id, taskCard.ProjectId);
            Assert.Equal(project.Name, taskCard.ProjectName);
        }

        [Fact]
        public async Task CreateManyTasks_TasksOrderedByDescendingByEndDates()
        {
            // Arrange
            var employee = employee1;
            var teamLeader = teamLeader1;

            await api.Auth.Login(teamLeader);
            var performer = new TaskPerformerModel(employee.Id, teamId);
            var task1 = await api.MarkTasks.CreateMarkTask(stageMark, performer: performer).Value();
            var task2 = await api.MarkTasks.CreateMarkTask(stageMark, null, task1.EndDate.AddDays(-2), performer).Value();
            var task3 = await api.MarkTasks.CreateMarkTask(stageMark, null, task1.EndDate.AddDays(-1), performer).Value();
            var tasks = new[] { task1, task2, task3 };

            // Act
            await api.Auth.Login(employee);
            var tasksByStatuses = await api.LaborAccounting.GetTaskCards().Value();

            // Assert
            var taskCards = tasksByStatuses.Tasks[UserTaskStatus.New];

            var expectedOrederIds = tasks.OrderByDescending(task => task.EndDate).Select(task => task.Id).ToArray();
            var actualOrderIds = taskCards.Select(taskCard => taskCard.Id).ToArray();
            Assert.Equal(expectedOrederIds, actualOrderIds);
        }

        [Fact]
        public async Task CreateTaskForAnotherEmployee_TasksForAnotherEmployeeDoesntContains()
        {
            // Arrange
            var employee = employee1;
            var anotherEmployee = employee2;
            var teamLeader = teamLeader1;

            await api.Auth.Login(teamLeader);
            var task = await api.MarkTasks.CreateMarkTask(stageMark, performer: new TaskPerformerModel(anotherEmployee.Id, teamId)).Value();

            // Act
            await api.Auth.Login(employee);
            var tasksByStatuses = await api.LaborAccounting.GetTaskCards().Value();

            // Assert
            Assert.Empty(tasksByStatuses.Tasks[UserTaskStatus.New]);
        }

        [Fact]
        public async Task SetPlannedAndActualTimeInAndOutTaskDurationAnd_AllTimeSummed()
        {
            // Arrange
            const int plannedTime = 60;
            const int actualTime = 120;

            var employee = employee1;
            var teamLeader = teamLeader1;

            await api.Auth.Login(teamLeader);
            var task = await api.MarkTasks.CreateMarkTask(stageMark, performer: new TaskPerformerModel(employee.Id, teamId)).Value();
            var taskDetal = await api.Tasks.GetTaskDetail(task.Id).Value();

            var dateBeforeTasDuration = task.StartDate.AddDays(-2);
            var dateInTaskDuration = task.StartDate.AddDays(+2);
            var dateAfterTaskDuration = task.EndDate.AddDays(+2);

            var dates = new[] { dateBeforeTasDuration, dateInTaskDuration, dateAfterTaskDuration };

            await api.UserTasks.SetMultiplePlannedTime(new MultipleTimeModel
            {
                UserTaskId = taskDetal.UserTaskId,
                TaskId = task.Id,
                UserId = employee.Id,
                Minutes = plannedTime,
                Days = dates
            });

            await api.Auth.Login(employee);
            await api.UserTasks.ChangeUserTaskStatus(task.Id, UserTaskStatus.InProgress, message: null);

            await api.UserTasks.SetMultipleActualTime(new MultipleTimeModel
            {
                UserTaskId = taskDetal.UserTaskId,
                TaskId = task.Id,
                UserId = employee.Id,
                Minutes = actualTime,
                Days = dates
            });

            // Act
            var tasksByStatuses = await api.LaborAccounting.GetTaskCards().Value();

            // Assert
            var taskCard = tasksByStatuses.Tasks[UserTaskStatus.InProgress].First();

            Assert.Equal(plannedTime * dates.Length, taskCard.TotalPlannedMinutes);
            Assert.Equal(actualTime * dates.Length, taskCard.TotalActualMinutes);
        }

        [Fact]
        public async Task ChangeAttachedUser_ForNewEmployeeTaskHasStatusIsNew()
        {
            // Arrange
            var employee = employee1;
            var anotherEmployee = employee2;
            var teamLeader = teamLeader1;

            await api.Auth.Login(teamLeader);
            var task = await api.MarkTasks.CreateMarkTask(stageMark, performer: new TaskPerformerModel(employee.Id, teamId)).Value();
            await api.Auth.Login(employee);
            await api.UserTasks.ChangeUserTaskStatus(task.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(task.Id, UserTaskStatus.Paused, message: "anyMessage");
            await api.Auth.Login(teamLeader);
            await api.UserTasks.ChangeAttachedUser(new UserTaskTeamModel
            {
                TaskId = task.Id,
                TeamId = teamId,
                UserId = anotherEmployee.Id
            });

            // Act
            await api.Auth.Login(anotherEmployee);
            var tasksByStatuses = await api.LaborAccounting.GetTaskCards().Value();

            // Assert
            Assert.Contains(tasksByStatuses.Tasks[UserTaskStatus.New],
                filter: taskCard => taskCard.Id == task.Id);
        }

        [Fact]
        public async Task ChangeAttachedUser_ForNewEmployeeTaskHasStatusIsDone()
        {
            // Arrange
            var employee = employee1;
            var anotherEmployee = employee2;
            var teamLeader = teamLeader1;

            await api.Auth.Login(teamLeader);
            var task = await api.MarkTasks.CreateMarkTask(stageMark, performer: new TaskPerformerModel(employee.Id, teamId)).Value();
            await api.Auth.Login(employee);
            await api.UserTasks.ChangeUserTaskStatus(task.Id, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(task.Id, UserTaskStatus.Paused, message: "anyMessage");
            await api.Auth.Login(teamLeader);
            await api.UserTasks.ChangeAttachedUser(new UserTaskTeamModel
            {
                TaskId = task.Id,
                TeamId = teamId,
                UserId = anotherEmployee.Id
            });

            // Act
            await api.Auth.Login(employee);
            var tasksByStatuses = await api.LaborAccounting.GetTaskCards().Value();

            // Assert
            Assert.Contains(tasksByStatuses.Tasks[UserTaskStatus.Done],
                filter: taskCard => taskCard.Id == task.Id);
        }

        [Fact]
        public async Task AttachUserToServiceTask_ServiceTaskNotDisplayed()
        {
            // Arrange
            var serviceTask = await api.ServiceTasks.CreateServiceTask().Value();
            await api.UserTasks.AttachUserToTask(employee1.Id, serviceTask.Id);

            await api.Auth.Login(employee1);

            // Act
            var response = await api.LaborAccounting.GetTaskCards();

            // Assert
            response.DoesNotContain(serviceTask.Id);
        }
    }
}
