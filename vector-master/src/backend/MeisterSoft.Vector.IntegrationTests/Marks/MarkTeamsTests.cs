using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Marks
{
    /// <summary>
    /// Test set for group of methods [ GetTeamsByMark, UpdateTeamsByMark ]
    /// </summary>
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public class MarkTeamsTests : BaseSharedTests, IAsyncLifetime
    {
        private TeamModel team;
        private Guid folderId;
        private Guid markId;

        public MarkTeamsTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture) 
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            team = await api.Teams.CreateTeam().Value();
            folderId = await api.Folders.CreateFolder().Id();
            markId = await api.Marks.CreateMark(folderId).Id();
        }

        [Fact]
        public async void GetTeamsByMark_AfterAttachTeamsToMark_AllTeamsReceived()
        {
            // Arrange
            await api.Marks.UpdateTeamsByMark(markId, new Guid[] { team.Id });

            // Act
            var teamIds = await api.Marks.GetTeamsByMark(markId);

            // Assert
            Assert.Single(teamIds);
            var receivedTeamId = teamIds.First();

            Assert.Equal(team.Id, receivedTeamId);
        }

        [Fact]
        public async void GetTeamsByMark_AfterDettachAllTeamsFromMark_TeamsListIsEmpty()
        {
            // Arrange

            await api.Marks.UpdateTeamsByMark(markId, new Guid[] { team.Id });
            await api.Marks.UpdateTeamsByMark(markId, new Guid[] { });

            // Act
            var receivedTeamIds = await api.Marks.GetTeamsByMark(markId);

            // Assert
            Assert.Empty(receivedTeamIds);
        }

        [Fact]
        public async void GetTeamsByMark_AfterDettachTeamFromMark_AttachedTeamContainsAndDetachedTeamNotContains()
        {
            // Arrange
            Guid oldTeamId = team.Id;
            Guid newTeamId = await api.Teams.CreateTeam().Id();

            await api.Marks.UpdateTeamsByMark(markId, new Guid[] { team.Id });
            await api.Marks.UpdateTeamsByMark(markId, new Guid[] { newTeamId });

            // Act
            var receivedTeamIds = await api.Marks.GetTeamsByMark(markId);

            // Assert
            Assert.Contains(newTeamId, receivedTeamIds);
            Assert.DoesNotContain(oldTeamId, receivedTeamIds);
        }

        [Fact]
        public async void GetTeamsByMark_DoubleAttachTheSomeTeam_TeamPresentInOneInstance()
        {
            // Arrange
            Guid teamId = await api.Teams.CreateTeam().Id();

            await api.Marks.UpdateTeamsByMark(markId, new Guid[] { teamId });
            await api.Marks.UpdateTeamsByMark(markId, new Guid[] { teamId });

            // Act
            var receivedTeamIds = await api.Marks.GetTeamsByMark(markId);

            // Assert
            Assert.Single(receivedTeamIds);
        }

        [Fact]
        public async void UpdateTeamsByMark_MarkHasTeams_NoContent()
        {
            // Arrange

            // Act
            var response = await api.Marks.UpdateTeamsByMark(markId, new Guid[] { team.Id });

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void UpdateTeamsByMark_NotExistTeam_NotFound()
        {
            // Arrange
            Guid nonexistentTeamId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Marks.UpdateTeamsByMark(markId, new Guid[] { nonexistentTeamId });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void UpdateTeamsByMark_DublicateTeam_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.UpdateTeamsByMark(markId, new Guid[] { team.Id, team.Id });

            // Assert
            ResponseAssert.BadRequest(response);
        }
    }
}
