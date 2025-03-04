using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class TeamsTests : BaseTests
    {
        public TeamsTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void CreateTeam_Correct_IdAnd2xx()
        {
            // Arrange
            var teamToCreate = ModelFactory.Create<CreateTeamModel>();

            // Act
            TeamModel createdTeam = await api.Teams.CreateTeam(teamToCreate).Value();

            // Assert
            Assert.NotEqual(Guid.Empty, createdTeam.Id);
            Assert.Equal(teamToCreate.Name, createdTeam.Name);
        }

        [Fact]
        public async void GetTeamById_CorrectTeamId_TeamReceived()
        {
            // Arrange
            var team = await api.Teams.CreateTeam().Value();

            // Act
            TeamModel model = (await api.Teams.GetTeamById(team.Id)).Value;

            // Assert
            Assert.Equal(team.Id, model.Id);
            Assert.Equal(team.Name, model.Name);
        }

        [Fact]
        public async void UpdateTeam_CorrectModel_TeamUpdated()
        {
            // Arrange
            Guid teamId = (await api.Teams.CreateTeam()).Value.Id;

            string newTeamName = "Updated Team A";

            // Act
            await api.Teams.UpdateTeam(teamId, new UpdateTeamModel { Name = newTeamName });

            // Assert
            TeamModel model = (await api.Teams.GetTeamById(teamId)).Value;
            Assert.Equal(newTeamName, model.Name);
        }

        [Fact]
        public async void UpdateUserInTeam_AttachUser_UserAttached()
        {
            // Arrange
            Guid teamId = (await api.Teams.CreateTeam()).Value.Id;

            await api.Teams.UpdateUsersInTeam(teamId, new Guid[1] { Users.Employee1.Id });

            // Act
            var teams = await api.Teams.GetAllTeams().Value();

            var team = teams.FirstOrDefault(m => m.Id == teamId);

            // Assert
            Assert.NotNull(team);
            Assert.Equal(1, team.UsersCount);
        }

        [Fact]
        public async void UpdateUserInTeam_DetachUser_UserDetachedAfterAttached()
        {
            // Arrange
            Guid teamId = (await api.Teams.CreateTeam()).Value.Id;

            await api.Teams.UpdateUsersInTeam(teamId, new Guid[1] { Users.Employee1.Id });

            await api.Teams.UpdateUsersInTeam(teamId, new Guid[0] { });

            // Act
            var teams = await api.Teams.GetAllTeams().Value();

            // Assert
            var model = teams.FirstOrDefault(m => m.Id == teamId);
            Assert.NotNull(model);
            Assert.Equal(0, model.UsersCount);
        }

        [Fact]
        public async void GetAllShortTeams_TeamWithUsersCreated_TeamContainsAndUsersCountAreEqualToExpected()
        {
            // Arrange
            const int expectedUsersCount = 1;
            var team = await api.Teams.CreateTeam().Value();
            await api.Teams.UpdateUsersInTeam(team.Id, new[] { Users.Tester.Id });

            // Act
            var response = await api.Teams.GetAllTeams();

            // Assert
            ResponseAssert.Ok(response);
            Assert.NotEmpty(response.Value);
            var receivedTeam = response.Value.First();

            Assert.Equal(team.Id, receivedTeam.Id);
            Assert.Equal(team.Name, receivedTeam.Name);
            Assert.Equal(expectedUsersCount, receivedTeam.UsersCount);
        }
    }
}
