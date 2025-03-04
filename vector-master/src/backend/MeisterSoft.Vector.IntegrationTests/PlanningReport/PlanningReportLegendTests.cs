using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.PlanningReport
{
    public class PlanningReportLegendTests : BaseTests
    {
        private const int plannedHours = 1;

        private readonly Guid userId;
        private readonly DateTime date;

        private FolderModel folder;
        private MarkModel mark;
        private ProjectGetModel project;
        private StageModel stage;

        private ProjectPostModel sourceProject;

        public PlanningReportLegendTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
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
        }
                
        [Fact]
        public async void SetPlannedTimeToMarkTasks_MarkTaskLineExistsAndCheckAllColumns()
        {
            // Arrange          
            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id).Value();

            var markTaskModelToCreate = ModelFactory.Create<CreateMarkTaskModel>();
            markTaskModelToCreate.StageMarkId = stageMark.Id;
            var task = await api.MarkTasks.CreateMarkTask(markTaskModelToCreate).Value();

            var team1 = await api.Teams.CreateTeam().Value();
            var team2 = await api.Teams.CreateTeam().Value();
            var team3 = await api.Teams.CreateTeam().Value();
            await api.Teams.UpdateUsersInTeam(team1.Id, new Guid[] { userId });
            await api.Teams.UpdateUsersInTeam(team2.Id, new Guid[] { userId });

            await api.StageMarks.AttachTeams(stageMark.Id, new Guid[] { team1.Id, team2.Id });

            await api.UserTasks.AttachUserToTask(userId, task.Id);
            await api.UserTasks.SetPlannedTime(new PlannedTimeModel
            {
                UserId = userId,
                Date = date,
                TaskId = task.Id,
                Minutes = plannedHours
            });

            // Act
            var response = await ResponseWaiter.GetWaitRespose(
                action: async () => await api.PlanningReport.GetLegend(),
                continuationCondition: r => r.Value.Count() == 0);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Single(response.Value);

            PlanningReportLegendModel planningReportDataLine = response.Value.First();

            Assert.Equal(task.Id, planningReportDataLine.TaskId);

            Assert.Equal(userId, planningReportDataLine.UserId);

            Assert.Equal(task.StartDate, planningReportDataLine.TaskDateRange.Start);
            Assert.Equal(task.EndDate, planningReportDataLine.TaskDateRange.End);

            Assert.Equal(project.Id, planningReportDataLine.Project.Id);
            Assert.Equal(project.Code, planningReportDataLine.Project.Value);

            Assert.Equal(stage.Id, planningReportDataLine.Stage.Id);
            Assert.Equal(stage.Name, planningReportDataLine.Stage.Value);

            Assert.Equal(stageMark.Id, planningReportDataLine.StageMark.Id);
            Assert.Equal(mark.Title, planningReportDataLine.StageMark.Value);

            AssertTeamsInPlanningReportDataLine(planningReportDataLine, team1, team2, team3);
        }

        private static void AssertTeamsInPlanningReportDataLine(PlanningReportLegendModel planningReportDataLine,
            TeamModel team1, TeamModel team2, TeamModel team3)
        {
            Assert.DoesNotContain(team3.Id, planningReportDataLine.Teams.Select(t => t.Id));
            Assert.Equal(2, planningReportDataLine.Teams.Count());

            var team1FromPlanningReportDataLine = planningReportDataLine.Teams.FirstOrDefault(t => t.Id == team1.Id);
            Assert.NotNull(team1FromPlanningReportDataLine);
            Assert.Equal(team1.Name, team1FromPlanningReportDataLine.Value);

            var team2FromPlanningReportDataLine = planningReportDataLine.Teams.FirstOrDefault(t => t.Id == team2.Id);
            Assert.NotNull(team2FromPlanningReportDataLine);
            Assert.Equal(team2.Name, team2FromPlanningReportDataLine.Value);
        }
    }
}
