using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.StageMarks
{
    public class StageMarksTests : BaseTests, IAsyncLifetime
    {
        private Guid folderId;
        private Guid markId;
        private Guid projectId;
        private Guid stageId;

        public StageMarksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            counterpartyId = await api.Counterparties.CreateCounterparty().Id();

            Guid currentUserId = Users.Tester.Id;

            folderId = await api.Folders.CreateFolder().Id();
            markId = await api.Marks.CreateMark(folderId).Id();
            projectId = await api.Projects.CreateProject(counterpartyId).Id();
            await api.Projects.SetManager(projectId, currentUserId);
            stageId = await api.Stages.CreateStage(projectId).Id();
        }

        [Fact]
        public async void GetStageMarkById_AfterCreated_CheckModel()
        {
            // Arrange
            var stageMark = await api.Stages.CreateStageMark(stageId, markId).Value();

            // Act
            var response = await api.StageMarks.GetStageMarkById(stageMark.Id);

            // Assert
            ResponseAssert.Ok(response);
            Assert.Equal(stageMark.Id, response.Value.Id);
            Assert.Equal(stageMark.MarkId, response.Value.MarkId);
        }

        [Fact]
        public async void GetStageMarkById_AfterStatusChangedToNotDefault_StatusEqualToSet()
        {
            // Arrange
            var stageMark = await api.Stages.CreateStageMark(stageId, markId).Value();
            await api.StageMarks.SetStatus(stageMark, StageMarkStatus.InProgress);

            // Act
            var actualStageMark = await api.StageMarks.GetStageMarkById(stageMark.Id).Value();

            // Assert
            Assert.Equal(StageMarkStatus.InProgress, actualStageMark.Status);
        }

        [Fact]
        public async void CreateStageMark_Normal_CheckCodeAndModel()
        {
            // Arrange

            // Act
            var response = await api.Stages.CreateStageMark(stageId, markId);

            // Assert
            ResponseAssert.Ok(response);
            Assert.NotEqual(Guid.Empty, response.Value.Id);
            Assert.Equal(markId, response.Value.MarkId);
        }

        [Fact]
        public async void CreateStageMark_ExistingMarkOnStage_BadRequest()
        {
            // Arrange
            await api.Stages.CreateStageMark(stageId, markId);

            // Act
            ActStarted();
            var response = await api.Stages.CreateStageMark(stageId, markId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void CreateStageMark_RecreateAfterDeleted_CheckCodeAndModel()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();
            await api.StageMarks.DeleteStageMark(stageMarkId);

            // Act
            var response = await api.Stages.CreateStageMark(stageId, markId);

            // Assert
            ResponseAssert.Ok(response);
            Assert.NotEqual(Guid.Empty, response.Value.Id);
            Assert.Equal(markId, response.Value.MarkId);
        }

        [Fact]
        public async void CreateStageMark_MarkHasTeams_TeamsAttachedToCreatedStageMark()
        {
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });

            // Act
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            // Assert
            var teams = await api.StageMarks.GetTeams(stageMarkId);

            Assert.Single(teams);

            var actualTeamId = teams.First();

            Assert.Equal(teamId, actualTeamId);
        }

        [Fact]
        public async void CreateStageMark_MarkHasDeletedTeams_DeletedTeamsNotCreatedInStageMark()
        {
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();
            Guid deletedTeamId = await api.Teams.CreateTeam().Id();

            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId, deletedTeamId });
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });

            // Act
            var stageMark = await api.Stages.CreateStageMark(stageId, markId).Value();

            // Assert
            Assert.Contains(teamId, stageMark.TeamIds);
            Assert.DoesNotContain(deletedTeamId, stageMark.TeamIds);
        }

        [Fact]
        public async void DeleteMark_AfterCreated_NoContent()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            // Act
            var response = await api.StageMarks.DeleteStageMark(stageMarkId);

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void DeleteMark_AfterTeamAttached_NoContent()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId });

            // Act
            var response = await api.StageMarks.DeleteStageMark(stageMarkId);

            // Assert
            ResponseAssert.NoContent(response);
        }

        //todo: добавить тест если команда добавленна нельзя удалять

        [Fact]
        public async void AttachTeamsToStageMark_ExistingTeams_NoContent()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            // Act
            var response = await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void AttachTeamsToStageMark_AfterAttachedThem_NoContent()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            // Act
            var response = await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void DetachTeamsToStageMark_AfterAttached_NoContent()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            // Act
            var response = await api.StageMarks.DetachTeams(stageMarkId, new Guid[] { teamId2 });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void DetachTeamsToStageMark_AfterDetached_NoContent()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            await api.StageMarks.DetachTeams(stageMarkId, new Guid[] { teamId2 });

            // Act
            var response = await api.StageMarks.DetachTeams(stageMarkId, new Guid[] { teamId2 });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void GetTeamsByStageMark_AfterAttachedThem_AllTeamsContainsInASingleCopy()
        {
            // Arrange
            const int expectedAttachedTeams = 2;

            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });
            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            // Act
            var teamIds = await api.StageMarks.GetTeams(stageMarkId);

            // Assert
            Assert.Equal(expectedAttachedTeams, teamIds.Count());
            Assert.Contains(teamId1, teamIds);
            Assert.Contains(teamId2, teamIds);
        }

        [Fact]
        public async void GetTeamsByStageMark_AfterAttached_AllTeamsContains()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            // Act
            var teamIds = await api.StageMarks.GetTeams(stageMarkId);

            // Assert
            Assert.Equal(2, teamIds.Count());
            Assert.Contains(teamId1, teamIds);
            Assert.Contains(teamId2, teamIds);
        }

        [Fact]
        public async void GetTeamsByStageMark_ReattachedAfterDetached_AllTeamsContains()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId });
            await api.StageMarks.DetachTeams(stageMarkId, new Guid[] { teamId });
            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId });

            // Act
            var teamIds = await api.StageMarks.GetTeams(stageMarkId);

            // Assert
            Assert.Single(teamIds);
            Assert.Contains(teamId, teamIds);
        }

        [Fact]
        public async void GetTeamsByStageMark_AfterDetached_DetachedTeamDoesntContains()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1, teamId2 });

            await api.StageMarks.DetachTeams(stageMarkId, new Guid[] { teamId2 });

            // Act
            var teamIds = await api.StageMarks.GetTeams(stageMarkId);

            // Assert
            Assert.Single(teamIds);
            Assert.Contains(teamId1, teamIds);
            Assert.DoesNotContain(teamId2, teamIds);
        }

        [Fact]
        public async void GetTeamsByStageMark_AfterAttached_DoesntAttachedTeamsDoesntContains()
        {
            // Arrange
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            Guid teamId1 = await api.Teams.CreateTeam().Id();
            Guid teamId2 = await api.Teams.CreateTeam().Id();

            await api.StageMarks.AttachTeams(stageMarkId, new Guid[] { teamId1 });

            // Act
            var teamIds = await api.StageMarks.GetTeams(stageMarkId);

            // Assert

            Assert.Single(teamIds);
            Assert.Contains(teamId1, teamIds);
            Assert.DoesNotContain(teamId2, teamIds);
        }

        [Fact]
        public async void CreateManyStageMark_MarkHasTeams_TeamsAttachedToCreatedStageMark()
        {
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();
            await api.Marks.UpdateTeamsByMark(markId, new[] { teamId });

            // Act
            var stageMark = await api.Stages.CreateStageMark(stageId, markId).Value();

            // Assert
            Assert.Single(stageMark.TeamIds);

            var actualTeamId = stageMark.TeamIds.First();

            Assert.Equal(teamId, actualTeamId);
        }

        [Fact]
        public async void CreateManyStageMarks_AllStagesAndMarksExists_AllReturned()
        {
            // Arrange
            const int expectedCreatedStageMarksCount = 2;

            Guid otherMarkId = await api.Marks.CreateMark(folderId).Id();

            // Act

            var response = await api.Stages.CreateManyStageMarks(stageId, new[]
            {
                 new CreateMarkOnStageModel
                {
                    MarkId = markId,
                    DateRange = new DateRangeModel
                    {
                        Start = ModelFactory.DefaultStartDate,
                        End = ModelFactory.DefaultEndDate
                    },
                    DocumentIds = new Guid[0],
                    Values = new ParameterValueModel[0]
                },
                new CreateMarkOnStageModel
                {
                    MarkId = otherMarkId,
                    DateRange = new DateRangeModel
                    {
                        Start = ModelFactory.DefaultStartDate,
                        End = ModelFactory.DefaultEndDate
                    },
                    DocumentIds = new Guid[0],
                    Values = new ParameterValueModel[0]
                }
            });

            // Assert
            ResponseAssert.Ok(response);

            Assert.Equal(expectedCreatedStageMarksCount, response.Value.Count());
        }

        [Fact]
        public async void CreateManyStageMarks_MarkIdNotExists_NotFound()
        {
            // Arrange
            Guid notExistsMarkId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Stages.CreateStageMark(stageId, notExistsMarkId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void CreateManyStageMarks_StageIdNotExists_NotFound()
        {
            // Arrange
            Guid notExistsStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Stages.CreateStageMark(notExistsStageId, markId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void CreateManyStageMarks_DateRangeNotSet_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Stages.CreateManyStageMarks(stageId, new[]
            {
                new CreateMarkOnStageModel
                {
                    MarkId = markId,
                    DateRange = null

                }
            });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void CreateManyStageMarksOnStage()
        {
            // Arrange
            const int expectedCreatedStageMarksCount = 2;

            Guid otherMarkId = await api.Marks.CreateMark(folderId).Id();

            // Act
            var response = await api.Stages.CreateManyStageMarks(stageId, new[]
            {
                new CreateMarkOnStageModel
                {
                    MarkId = markId,
                    DateRange = new DateRangeModel
                    {
                        Start = ModelFactory.DefaultStartDate,
                        End = ModelFactory.DefaultEndDate
                    },
                    DocumentIds = new Guid[0],
                    Values = new ParameterValueModel[0]
                },
                new CreateMarkOnStageModel
                {
                    MarkId = otherMarkId,
                    DateRange = new DateRangeModel
                    {
                        Start = ModelFactory.DefaultStartDate,
                        End = ModelFactory.DefaultEndDate
                    },
                    DocumentIds = new Guid[0],
                    Values = new ParameterValueModel[0]
                }
            });

            // Assert
            ResponseAssert.Ok(response);

            Assert.Equal(expectedCreatedStageMarksCount, response.Value.Count());
        }

        [Fact]
        public async void CreateStageMark_ByPartMarkWithoutParameters_Created()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(markId).Value();

            // Act
            var response = await api.Stages.CreateStageMark(stageId, partMark.Id);

            // Assert
            response.Ok();
        }

        [Fact]
        public async void CreateStageMark_ByPartMarkHasParameters_Created()
        {
            // Arrange
            var markParameter = await api.MarkParameters.CreateMarkParameter(markId).Value();

            var partMark = await api.Marks.AddPartMark(markId).Value();

            // Act
            var response = await api.Stages.CreateStageMark(stageId, partMark.Id, parameterValues:
                new ParameterValueModel[]
                {
                    new ParameterValueModel(markParameter.Id, 5)
                });

            // Assert
            response.Ok();
        }
    }
}
