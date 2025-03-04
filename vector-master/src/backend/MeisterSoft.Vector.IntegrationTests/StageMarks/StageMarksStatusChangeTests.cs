using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.StageMarks
{
    public sealed class StageMarksStatusChangeTests : BaseTests
    {
        private readonly TestUser teamleader;
        private readonly TestUser projectManager;

        private StageMarkModel stageMark;

        public StageMarksStatusChangeTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            teamleader = Users.Teamleader1;
            projectManager = Users.ProjectManager1;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var teamId = await api.CreateTeamWithUsers(teamleader.Id);
            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            await api.Marks.UpdateTeamsByMark(mark.Id, new[] { teamId });

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(project.Id, projectManager.Id);
            var stage = await api.Stages.CreateStage(project).Value();
            stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
        }

        [Theory]
        [InlineData(RoleNames.Teamleader, StageMarkStatus.New, StageMarkStatus.InProgress)]
        [InlineData(RoleNames.Teamleader, StageMarkStatus.InProgress, StageMarkStatus.New)]
        [InlineData(RoleNames.Teamleader, StageMarkStatus.InProgress, StageMarkStatus.Done)]
        [InlineData(RoleNames.ProjectManager, StageMarkStatus.New, StageMarkStatus.InProgress)]
        [InlineData(RoleNames.ProjectManager, StageMarkStatus.InProgress, StageMarkStatus.New)]
        [InlineData(RoleNames.ProjectManager, StageMarkStatus.InProgress, StageMarkStatus.Done)]
        [InlineData(RoleNames.ProjectManager, StageMarkStatus.Done, StageMarkStatus.InProgress)]
        [InlineData(RoleNames.ProjectManager, StageMarkStatus.Done, StageMarkStatus.New)]
        public async Task Success(string roleName, StageMarkStatus fromStatus, StageMarkStatus toStatus)
        {
            // Arrange
            await Login(roleName);

            await PrepareStatus(fromStatus);

            // Act
            var response = await api.StageMarks.SetStatus(stageMark, toStatus);

            // Assert
            response.IsSuccessfulCode();
        }

        [Theory]
        [InlineData(RoleNames.Teamleader, StageMarkStatus.Done, StageMarkStatus.InProgress)]
        [InlineData(RoleNames.Teamleader, StageMarkStatus.Done, StageMarkStatus.New)]
        [InlineData(RoleNames.Teamleader, StageMarkStatus.New, StageMarkStatus.Done)]
        [InlineData(RoleNames.ProjectManager, StageMarkStatus.New, StageMarkStatus.Done)]
        public async Task BadRequest(string roleName, StageMarkStatus fromStatus, StageMarkStatus toStatus)
        {
            // Arrange
            await Login(roleName);

            await PrepareStatus(fromStatus);

            // Act
            ActStarted();
            var response = await api.StageMarks.SetStatus(stageMark, toStatus);

            // Assert
            response.BadRequest(StageMarksServiceValidator.CannotChangeStatusMessage);
        }

        private async Task Login(string roleName)
        {
            switch (roleName)
            {
                case "teamleader": await api.Auth.Login(teamleader); break;
                case "projectManager": await api.Auth.Login(projectManager); break;
            }
        }

        private async Task PrepareStatus(StageMarkStatus fromStatus)
        {
            if (fromStatus == StageMarkStatus.New)
                return;

            if (fromStatus == StageMarkStatus.InProgress)
            {
                await api.StageMarks.SetStatus(stageMark, StageMarkStatus.InProgress);
                return;
            }

            if (fromStatus == StageMarkStatus.Done)
            {
                await api.StageMarks.SetStatus(stageMark, StageMarkStatus.InProgress);
                await api.StageMarks.SetStatus(stageMark, StageMarkStatus.Done);
                return;
            }
        }

        private static class RoleNames
        {
            public const string Teamleader = "teamleader";
            public const string ProjectManager = "projectManager";
        }
    }
}
