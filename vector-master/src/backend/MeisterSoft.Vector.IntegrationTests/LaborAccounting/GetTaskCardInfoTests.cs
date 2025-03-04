using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.LaborAccounting
{
    public class GetTaskCardInfoTests : BaseTests
    {
        private readonly int plannedMinutes = 60;
        private readonly int actualMinutes = 60;

        private readonly DateTime date = DateTime.Now;

        private readonly TestUser teamLeader;
        private readonly TestUser employee;
        private readonly TestUser anotherEmployee;

        private StageMarkModel stageMark;
        private Guid teamId;

        public GetTaskCardInfoTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            teamLeader = Users.Teamleader1;
            employee = Users.Employee1;
            anotherEmployee = Users.Employee2;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            teamId = await api.CreateTeamWithUsers(teamLeader.Id, employee.Id, anotherEmployee.Id);

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder, new[] { teamId }).Value();

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();

            stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
        }

        [Fact]
        public async Task UserTaskIdNotExists_NotFoundWithExpectedMessage()
        {
            // Arrange
            Guid nonexistentUserTaskId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCardInfo(nonexistentUserTaskId, date);

            // Assert
            response.EntityNotFound<UserTask>(nonexistentUserTaskId);
        }

        //todo: сделать 
        [Fact]
        public async Task UserTaskBelongsAnotherUser_ForbiddenWithExpectedMessage()
        {
            // Arrange
            var task = await api.MarkTasks.CreateMarkTask(stageMark,
                performer: new TaskPerformerModel(employee.Id, teamId)).Value();
            var userTaskId = task.UserTaskId.Value;

            var anotherTask = await api.MarkTasks.CreateMarkTask(stageMark,
                performer: new TaskPerformerModel(anotherEmployee.Id, teamId)).Value();
            var anotherUserTaskId = anotherTask.UserTaskId.Value;

            await api.Auth.Login(employee);

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCardInfo(anotherUserTaskId, date);

            // Assert
            response.Forbidden("UserTask belongs to another User.");
        }

        [Fact]
        public async Task SetPlannedAndActualTime_PlannedAndActualTimeEqualToExpected()
        {
            // Arrange          
            var task = await api.MarkTasks.CreateMarkTask(stageMark,
                performer: new TaskPerformerModel(employee.Id, teamId)).Value();
            var userTaskId = task.UserTaskId.Value;

            var anotherTask = await api.MarkTasks.CreateMarkTask(stageMark,
                performer: new TaskPerformerModel(employee.Id, teamId)).Value();

            await api.UserTasks.SetPlannedTime(task, employee, plannedMinutes, date);

            await api.Auth.Login(employee);

            await api.UserTasks.ChangeUserTaskStatus(task, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.SetActualTime(task, employee, userTaskId, actualMinutes, date);

            // Act
            var response = await api.LaborAccounting.GetTaskCardInfo(userTaskId, date);

            // Assert
            var taskCardInfo = response.Value;
            Assert.Equal(plannedMinutes, taskCardInfo.PlannedMinutes);
            Assert.Equal(actualMinutes, taskCardInfo.ActualMinutes);
        }

        [Fact]
        public async Task SetActualTimeToAnotherTasks_ActualTimeNotChangedAndAvailableActualEqualToExpected()
        {
            // Arrange
            int anotherActualMinutes = 60;
            var task = await api.MarkTasks.CreateMarkTask(stageMark,
                performer: new TaskPerformerModel(employee.Id, teamId)).Value();
            var userTaskId = task.UserTaskId.Value;

            var anotherTask = await api.MarkTasks.CreateMarkTask(stageMark,
                performer: new TaskPerformerModel(employee.Id, teamId)).Value();
            var anotherUserTaskId = anotherTask.UserTaskId.Value;

            await api.UserTasks.SetPlannedTime(task, employee, plannedMinutes, date);
            await api.UserTasks.SetPlannedTime(anotherTask, employee, plannedMinutes, date);

            await api.Auth.Login(employee);

            await api.UserTasks.ChangeUserTaskStatus(task, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.ChangeUserTaskStatus(anotherTask, UserTaskStatus.InProgress, message: null);
            await api.UserTasks.SetActualTime(task, employee, userTaskId, actualMinutes, date);
            await api.UserTasks.SetActualTime(anotherTask, employee, anotherUserTaskId, anotherActualMinutes, date);

            // Act
            var response = await api.LaborAccounting.GetTaskCardInfo(userTaskId, date);

            // Assert
            var taskCardInfo = response.Value;
            Assert.Equal(actualMinutes, taskCardInfo.ActualMinutes);

            int expectedAvailableActualMinutes = DomainConsts.MaxActualMinutesForAllTasksInDay
                - (actualMinutes + anotherActualMinutes);

            Assert.Equal(expectedAvailableActualMinutes, taskCardInfo.AvailableActualMinutes);
        }
    }
}
