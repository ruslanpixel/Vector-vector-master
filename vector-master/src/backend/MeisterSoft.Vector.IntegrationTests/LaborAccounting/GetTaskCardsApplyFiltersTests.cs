using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Serilog.Events;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.LaborAccounting
{
    public class GetTaskCardsApplyFiltersTests : BaseTests
    {
        private FolderModel folder;
        private MarkModel mark;
        private MarkModel anotherMark;
        private ProjectGetModel project;
        private StageModel stage;
        private StageModel anotherStage;
        private StageMarkModel stageMark;
        private StageMarkModel stageMarkByAnotherStage;
        private Guid teamId;
        private TaskModel task;
        private TaskModel anotherTask;
        private TaskModel taskByAnotherStageMark;

        private ProjectGetModel anotherProject;
        private StageModel stageByAnotherProject;
        private StageMarkModel stageMarkByAnotherProject;
        private TaskModel taskByAnotherProject;


        // User actors
        private readonly TestUser teamLeader;
        private readonly TestUser anotherTeamLeader;
        private readonly TestUser employee;

        private static readonly DateTime endDateOfFirstTask = ModelFactory.DefaultEndDate.AddDays(-5);
        private static readonly DateTime startDateOfSecondTask = ModelFactory.DefaultEndDate.AddDays(-3);

        private static readonly DateTime dateBetweenFirstAndSecondTasks = ModelFactory.DefaultEndDate.AddDays(-4);

        public GetTaskCardsApplyFiltersTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            teamLeader = Users.Teamleader1;
            anotherTeamLeader = Users.Teamleader2;
            employee = Users.Employee1;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            teamId = await api.CreateTeamWithUsers(teamLeader.Id, anotherTeamLeader.Id, employee.Id);

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder, new[] { teamId }).Value();
            anotherMark = await api.Marks.CreateMark(folder, new[] { teamId }).Value();

            project = await api.Projects.CreateProject(counterpartyId).Value();
            stage = await api.Stages.CreateStage(project).Value();
            anotherStage = await api.Stages.CreateStage(project).Value();
            stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
            stageMarkByAnotherStage = await api.Stages.CreateStageMark(anotherStage, anotherMark).Value();

            anotherProject = await api.Projects.CreateProject(counterpartyId).Value();
            stageByAnotherProject = await api.Stages.CreateStage(anotherProject).Value();

            stageMarkByAnotherProject = await api.Stages.CreateStageMark(stageByAnotherProject, mark).Value();

            task = await CreateTask(stageMark, teamLeader, anotherTeamLeader,
                endDateOfFirstTask);

            anotherTask = await CreateTask(stageMark, anotherTeamLeader, teamLeader,
                startDateOfSecondTask);
                       
            taskByAnotherStageMark = await CreateTask(stageMarkByAnotherStage, teamLeader, teamLeader);

            taskByAnotherProject = await CreateTask(stageMarkByAnotherProject, teamLeader, teamLeader);

            await api.Auth.Login(employee);

            async Task<TaskModel> CreateTask(StageMarkModel _stageMark, TestUser _createar, TestUser _assigner,
                DateTime? startDate = null, DateTime? endDate = null)
            {
                await api.Auth.Login(_createar);
                var createdTask = await api.MarkTasks.CreateMarkTask(_stageMark, startDate, endDate).Value();
                await api.Auth.Login(_assigner);
                await api.UserTasks.AttachUserToTask(new UserTaskTeamModel
                {
                    TaskId = createdTask.Id,
                    UserId = employee.Id,
                    TeamId = teamId
                });

                return createdTask;
            }
        }

        [Fact]
        public async Task ApplyProjectId_TaskByProjectDisplayedAndTaskByAnotherProjectNotDisplayed()
        {
            // Arrange
            var projectIds = new Guid[] { project.Id };

            // Act
            var response = await api.LaborAccounting.GetTaskCards(projectIds: projectIds);

            // Assert
            response.Contains(task);
            response.DoesNotContain(taskByAnotherProject);
        }

        [Fact]
        public async Task ApplyStageMarkId_TaskByStageMarkDisplayedAndTaskByAnotherStageMarkNotDisplayed()
        {
            // Arrange
            var markIds = new Guid[] { mark.Id };

            // Act
            var response = await api.LaborAccounting.GetTaskCards(stageMarkIds: markIds);

            // Assert
            response.Contains(task);
            response.DoesNotContain(taskByAnotherStageMark);
        }

        [Fact]
        public async Task ApplyAuthorId_TaskByAuthorDisplayedAndTaskByAnotherAuthorNotDisplayed()
        {
            // Arrange
            var authorIds = new Guid[] { teamLeader.Id };

            // Act
            var response = await api.LaborAccounting.GetTaskCards(authorIds: authorIds);

            // Assert
            response.Contains(task);
            response.DoesNotContain(anotherTask);
        }

        [Fact]
        public async Task ApplyDateRange_TaskByNotIntersectedPeriodNotDisplayed()
        {
            // Arrange
            DateRangeModel dateRange = new DateRangeModel(ModelFactory.DefaultStartDate,
                dateBetweenFirstAndSecondTasks);

            // Act
            var response = await api.LaborAccounting.GetTaskCards(duration: dateRange);

            // Assert
            response.Contains(task);
            response.DoesNotContain(anotherTask);
        }

        [Fact]
        public async Task ApplyAllFilters_ExpectedTaskDisplayed()
        {
            // Arrange
            DateRangeModel dateRange = new DateRangeModel(ModelFactory.DefaultStartDate,
                dateBetweenFirstAndSecondTasks);
            var projectIds = new Guid[] { project.Id };
            var markIds = new Guid[] { mark.Id };
            var authorIds = new Guid[] { teamLeader.Id };

            // Act
            var response = await api.LaborAccounting.GetTaskCards(new GetTaskCardsFiltersModel
            {
                Duration = dateRange,
                ProjectIds = projectIds,
                MarkIds = markIds,
                AuthorIds = authorIds
            });

            // Assert
            response.Contains(task);
            response.DoesNotContain(taskByAnotherProject, taskByAnotherStageMark, anotherTask);
        }

        [Fact]
        public async Task NotApplyAllFilters_AllTasksDisplayed()
        {
            // Arrange

            // Act
            var response = await api.LaborAccounting.GetTaskCards();

            // Assert
            response.Contains(task, taskByAnotherProject, taskByAnotherStageMark, anotherTask);
        }
    }
}
