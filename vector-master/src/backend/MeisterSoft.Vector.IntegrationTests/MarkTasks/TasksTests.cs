using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.MarkTasks
{
    public class TasksTests : BaseTests
    {
        private Guid markId;

        public TasksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var teamId = await api.CreateTeamWithUsers(Users.Tester.Id, Users.Employee1.Id);

            var folder = await api.Folders.CreateFolder().Value();
            markId = await api.Marks.CreateMark(folder).Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });
        }

        [Fact]
        public async void CreateMarkTask_Correct_IdAnd2xx()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();


            var task = ModelFactory.Create<CreateMarkTaskModel>();
            task.StageMarkId = stageMarkId;

            // Act
            var response = await api.MarkTasks.CreateMarkTask(task);
            TaskModel createdTask = response.Value;

            // Assert
            Assert.NotEqual(Guid.Empty, createdTask.Id);
            Assert.Equal(task.Name, createdTask.Name);
            Assert.Equal(task.Description, createdTask.Description);
            Assert.Equal(task.StartDate, createdTask.StartDate);
            Assert.Equal(task.EndDate, createdTask.EndDate);
            Assert.Equal(stageMarkId, createdTask.StageMarkId);
            Assert.Null(createdTask.TemplateTaskId);
        }

        [Fact]
        public async void GetMarkTaskById_AfterCreatedTask_TasksReceived()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            var task = ModelFactory.Create<CreateMarkTaskModel>();
            task.StageMarkId = stageMarkId;
            Guid taskId = await api.MarkTasks.CreateMarkTask(task).Id();

            // Act
            var recivedTask = await api.Tasks.GetTaskDetail(taskId).Value();

            // Assert
            Assert.NotEqual(Guid.Empty, recivedTask.TaskId);
            Assert.Equal(task.Name, recivedTask.TaskName);
            Assert.Equal(task.Description, recivedTask.TaskDescription);
            Assert.Equal(task.StartDate, recivedTask.TaskDuration.Start);
            Assert.Equal(task.EndDate, recivedTask.TaskDuration.End);
            Assert.Equal(stageMarkId, recivedTask.StageMarkId);
        }

        [Fact]
        public async void UpdateMarkTask_CorrectModel_TaskUpdated()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            var createdTask = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();

            var taskToUpdate = createdTask.ToUpdate();
            taskToUpdate.Name = "Updated Team A";
            taskToUpdate.Description = "New Descr";
            taskToUpdate.StartDate = taskToUpdate.StartDate.Value.AddDays(1);
            taskToUpdate.EndDate = taskToUpdate.EndDate.Value.AddDays(-1);

            // Act
            await api.Tasks.UpdateTask(createdTask.Id, taskToUpdate);

            var model = await api.Tasks.GetTaskDetail(createdTask.Id).Value();

            // Assert
            Assert.Equal("Updated Team A", model.TaskName);
            Assert.Equal("New Descr", model.TaskDescription);
            Assert.Equal(taskToUpdate.StartDate, model.TaskDuration.Start);
            Assert.Equal(taskToUpdate.EndDate, model.TaskDuration.End);
        }

        [Fact]
        public async void UpdateMarkTask_CorrectModel_NoContent()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            var createdTask = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();

            var taskToUpdate = createdTask.ToUpdate();
            taskToUpdate.Name = "Updated Team A";
            taskToUpdate.Description = "New Descr";
            taskToUpdate.StartDate = taskToUpdate.StartDate.Value.AddDays(1);
            taskToUpdate.EndDate = taskToUpdate.EndDate.Value.AddDays(-1);

            // Act
            var response = await api.Tasks.UpdateTask(createdTask.Id, taskToUpdate);

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void CretaeMarkTask_StageMarkHasTaskWithSomeName_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            string name = "AnyName";

            await api.MarkTasks.CreateMarkTask(stageMarkId, name).Value();

            // Act
            ActStarted();
            var response = await api.MarkTasks.CreateMarkTask(stageMarkId, name);

            // Assert
            ResponseAssert.BadRequest(response);
            Assert.Contains("Task with same name already exists!", response.Content);
        }

        [Fact]
        public async void CretaeMarkTask_AfterDeletedMarkHasTaskWithSomeName_TaskCreated()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            string name = "AnyName";

            var taskId = await api.MarkTasks.CreateMarkTask(stageMarkId, name).Id();
            await api.Tasks.DeleteTask(taskId);

            // Act
            var response = await api.MarkTasks.CreateMarkTask(stageMarkId, name);

            // Assert
            ResponseAssert.Created(response);
        }

        [Fact]
        public async void UpdateMarkTask_StageMarkHasTaskWithSomeName_BadRequest()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            string name = "AnyName";

            await api.MarkTasks.CreateMarkTask(stageMarkId, name).Value();
            var createdTask = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();

            var taskToUpdate = createdTask.ToUpdate();
            taskToUpdate.Name = name;

            // Act
            ActStarted();
            var response = await api.Tasks.UpdateTask(createdTask.Id, taskToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
            Assert.Contains("Task with same name already exists!", response.Content);
        }

        [Fact]
        public async void UpdateMarkTask_NameNoChanged_NoContent()
        {
            // Arrange
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            var createdTask = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();

            var taskToUpdate = createdTask.ToUpdate();

            // Act
            var response = await api.Tasks.UpdateTask(createdTask.Id, taskToUpdate);

            // Assert
            ResponseAssert.NoContent(response);
        }
        
        [Fact]
        public async Task CreateMarkTask_StartDateLessStageStartDate_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();
            var stageMarkId = await api.Stages.CreateStageMark(stage.Id, markId).Id();

            // Act
            var taskToCreate = ModelFactory.Create<CreateMarkTaskModel>();
            taskToCreate.StartDate = stage.StartDate.AddDays(-1);
            taskToCreate.EndDate = stage.EndDate;
            taskToCreate.StageMarkId = stageMarkId;

            ActStarted();
            var response = await api.MarkTasks.CreateMarkTask(taskToCreate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task CreateTask_EndDateMoreStageEndDate_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();
            var stageMarkId = await api.Stages.CreateStageMark(stage.Id, markId).Id();

            // Act
            var taskToCreate = ModelFactory.Create<CreateMarkTaskModel>();
            taskToCreate.StartDate = stage.StartDate;
            taskToCreate.EndDate = stage.EndDate.AddDays(1);
            taskToCreate.StageMarkId = stageMarkId;

            ActStarted();
            var response = await api.MarkTasks.CreateMarkTask(taskToCreate);
            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateTask_StartDateLessStageStartDate_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();
            var stageMarkId = await api.Stages.CreateStageMark(stage.Id, markId).Id();

            var task = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();

            // Act
            var taskToUpdate = task.ToUpdate();
            taskToUpdate.StartDate = stage.StartDate.AddDays(-1);
            taskToUpdate.EndDate = stage.EndDate;

            ActStarted();
            var response = await api.Tasks.UpdateTask(task.Id, taskToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task UpdateTask_EndDateMoreStageEndDate_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();
            var stageMarkId = await api.Stages.CreateStageMark(stage.Id, markId).Id();
            var task = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();

            // Act
            var taskToUpdate = task.ToUpdate();
            taskToUpdate.StartDate = stage.StartDate;
            taskToUpdate.EndDate = stage.EndDate.AddDays(1);

            ActStarted();
            var response = await api.Tasks.UpdateTask(task.Id, taskToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }
    }
}
