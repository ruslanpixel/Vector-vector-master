using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Application.LaborAccounting.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.LaborAccounting
{
    public class GetTaskCardsDublicatesFiltersTests : BaseTests
    {
        private FolderModel folder;
        private MarkModel mark;
        private ProjectGetModel project;
        private StageModel stage;
        private StageMarkModel stageMark;

        private readonly TestUser teamLeader1;

        public GetTaskCardsDublicatesFiltersTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            teamLeader1 = Users.Teamleader1;
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();

            project = await api.Projects.CreateProject(counterpartyId).Value();
            stage = await api.Stages.CreateStage(project).Value();
            stageMark = await api.Stages.CreateStageMark(stage, mark).Value();
        }

        [Fact]
        public async Task ProjectIdDublicate_BadRequestWithExpectedMessage()
        {
            // Arrange
            var projectIds = new Guid[] { project.Id, project.Id };

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(projectIds: projectIds);

            // Assert
            response.BadRequest(string.Format(FilterValuesValidator.uniquePattern,
                nameof(GetTaskCardsFiltersModel.ProjectIds)));
        }

        [Fact]
        public async Task StageMarkIdDublicate_BadRequestWithExpectedMessage()
        {
            // Arrange
            var stageMarkIds = new Guid[] { stageMark.Id, stageMark.Id };

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(stageMarkIds: stageMarkIds);

            // Assert
            response.BadRequest(string.Format(FilterValuesValidator.uniquePattern,
                nameof(GetTaskCardsFiltersModel.MarkIds)));
        }

        [Fact]
        public async Task AuthorIdDublicate_BadRequestWithExpectedMessage()
        {
            // Arrange
            var authorIds = new Guid[] { teamLeader1.Id, teamLeader1.Id };

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(authorIds: authorIds);

            // Assert
            response.BadRequest(string.Format(FilterValuesValidator.uniquePattern,
                nameof(GetTaskCardsFiltersModel.AuthorIds)));
        }
    }
}
