using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.PlanningReport
{
    public class PlanningReportLegendRecalculatedTests : BaseTests, IAsyncLifetime
    {
        private const int plannedHours = 1;

        private readonly Guid userId;
        private readonly DateTime date;

        private FolderModel folder;
        private MarkModel mark;
        private ProjectGetModel project;
        private StageModel stage;

        private ProjectPostModel sourceProject;

        private string startedContent;

        public PlanningReportLegendRecalculatedTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            userId = Users.Tester.Id;
            date = DateTime.Parse("2019-03-13T21:00:00Z").ToUniversalTime();
        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder.Id).Value();

            sourceProject = ModelFactory.Create<ProjectPostModel>();
            sourceProject.Customer = new CounterpartyModel { Id = counterpartyId };

            project = await api.Projects.CreateProject(sourceProject).Value();
            await api.Projects.SetManager(project.Id, userId);
            stage = await api.Stages.CreateStage(project.Id).Value();

            startedContent = await api.PlanningReport.GetLegend().Content();
        }

        [Fact]
        public async void ChangeProjectCode()
        {
            // Arrange         
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await ChangeCode();

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact]
        public async void ChangeStageName()
        {
            // Arrange 
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await RenameStage(stage);

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact]
        public async void ChangeTaskName()
        {
            // Arrange         
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await RenameTask(arrangedContent.Task);

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact]
        public async void ChangeTaskStartDate()
        {
            // Arrange         
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await ChangeStartDateOfTask(arrangedContent.Task);

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact]
        public async void ChangeTaskEndDate()
        {
            // Arrange         
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await ChangeEndDateOfTask(arrangedContent.Task);

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact(Skip = "NotImplemented")]
        public async void ChangeMarkTitle()
        {
            // Arrange       
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await ChangeTitleOfMark(mark, arrangedContent.Task);

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact(Skip = "NotImplemented")]
        public async void RenameTeamOnStageMark()
        {
            // Arrange       
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await RenameTeam(arrangedContent.Team);

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact(Skip = "NotImplemented")]
        public async void AttachTeamToStageMark()
        {
            // Arrange       
            var arrangedContent = await PrepareWithStageMark();

            // Act
            await CreateTeamWithUserAndAttachToStageMark(userId, arrangedContent.StageMarkId);

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        [Fact(Skip = "NotImplemented")]
        public async void DetachTeamToStageMark()
        {
            // Arrange       
            var arrangedContent = await PrepareWithStageMark();
            var anotherTeam = await CreateTeamWithUserAndAttachToStageMark(userId, arrangedContent.StageMarkId);

            // Act          
            await api.StageMarks.DetachTeams(arrangedContent.StageMarkId, new[] { anotherTeam.Id });

            // Assert
            await AssertDifferentContents(arrangedContent);
        }

        //todo: вынести утилитарные методы

        private async Task ChangeCode()
        {
            var projectToUpdate = sourceProject.ToUpdate();
            projectToUpdate.Code = "newCode";
            await api.Projects.UpdateProject(project.Id, projectToUpdate);
        }

        private async Task ChangeTitleOfMark(MarkModel mark, TaskModel task)
        {
            var markToUpdate = mark.ToUpdate();
            markToUpdate.Title = "newMarkName";
            await api.Marks.UpdateMark(task.Id, markToUpdate);
        }

        private async Task RenameStage(StageModel stage)
        {
            var stageToUpdate = stage.ToUpdate();
            stageToUpdate.Name = "newStageName";
            await api.Stages.UpdateStage(stage.Id, stageToUpdate);
        }

        private async Task RenameTeam(TeamModel team)
        {
            var teamToUpdate = team.ToUpdate();
            teamToUpdate.Name = "NewTeamName";

            await api.Teams.UpdateTeam(team.Id, teamToUpdate);
        }

        private async Task RenameTask(TaskModel taskModel)
        {
            var taskToUpdate = taskModel.ToUpdate();
            taskToUpdate.Name = "newTaskName";
            await api.Tasks.UpdateTask(taskModel.Id, taskToUpdate);
        }

        private async Task ChangeStartDateOfTask(TaskModel taskModel)
        {
            var taskToUpdate = taskModel.ToUpdate();
            taskToUpdate.StartDate = taskToUpdate.StartDate.Value.AddDays(+1);
            await api.Tasks.UpdateTask(taskModel.Id, taskToUpdate);
        }

        private async Task ChangeEndDateOfTask(TaskModel taskModel)
        {
            var taskToUpdate = taskModel.ToUpdate();
            taskToUpdate.EndDate = taskToUpdate.EndDate.Value.AddDays(-1);
            await api.Tasks.UpdateTask(taskModel.Id, taskToUpdate);
        }

        private async Task<TeamModel> CreateTeamWithUserAndAttachToStageMark(Guid userId, Guid stageMarkId)
        {
            var team = await api.Teams.CreateTeam().Value();
            await api.Teams.UpdateUsersInTeam(team.Id, new Guid[] { userId });
            await api.StageMarks.AttachTeams(stageMarkId, new[] { team.Id });

            return team;
        }

        //todo: добавить тест SetPlannedTime для другово человека

        private async Task<string> GetReportDataContentWithAwait(string content, bool withThrownException = true)
        {
            return await ResponseWaiter.GetWaitRespose(
                     action: async () => await api.PlanningReport.GetLegend(),
                     continuationCondition: r => r.Content == content).Content();
        }

        private async Task SetPlannedTimeToTask(Guid taskId)
        {
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                UserId = userId,
                Date = date,
                TaskId = taskId,
                Minutes = plannedHours
            });
        }

        private async Task<StageMarkArrangedContent> PrepareWithStageMark()
        {
            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder.Id).Value();
            Guid stageMarkId = await api.Stages.CreateStageMark(stage.Id, mark.Id).Id();
            var task = await api.MarkTasks.CreateMarkTask(stageMarkId).Value();
            var team = await CreateTeamWithUserAndAttachToStageMark(userId, stageMarkId);
            await api.UserTasks.AttachUserToTask(userId, task.Id);
            await SetPlannedTimeToTask(task.Id);
            string content = await GetReportDataContentWithAwait(startedContent);

            return new StageMarkArrangedContent
            {
                Task = task,
                Team = team,
                Content = content,
                StageMarkId = stageMarkId
            };
        }

        private async Task AssertDifferentContents(BaseArrangedContent arrangedContent)
        {
            string newContent = await GetReportDataContentWithAwait(arrangedContent.Content);
            Assert.NotEqual(arrangedContent.Content, newContent);
        }

        private class StageMarkArrangedContent : BaseArrangedContent
        {
            public TaskModel Task { get; set; }
            public TeamModel Team { get; set; }
            public Guid StageMarkId { get; set; }
        }

        private abstract class BaseArrangedContent
        {
            public string Content { get; set; }
        }
    }
}
