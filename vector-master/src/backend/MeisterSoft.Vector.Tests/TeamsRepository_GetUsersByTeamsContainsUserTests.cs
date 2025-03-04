using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Infrastructure.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public class TeamsRepository_GetUsersByTeamsContainsUserTests
    {
        private readonly Mock<IGetQueryableQuery> getQueryableQueryMock;
        private readonly TeamsRepository teamsRepository;

        public TeamsRepository_GetUsersByTeamsContainsUserTests()
        {
            getQueryableQueryMock = new Mock<IGetQueryableQuery>();
            teamsRepository = new TeamsRepository(getQueryableQueryMock.Object);
        }

        [Fact]
        public async Task TeamDoesntHasCurrentUser_TeamDoesntContainsInResult()
        {
            // Arrange
            var currentUserId = Guid.NewGuid();

            var team = CreateTeam();

            PutTeamsToMock(team);

            // Act
            var result = await GetUsersByTeamsContainsUser(currentUserId);

            // Assert
            Assert.DoesNotContain(team.Id, result.Keys);
        }


        [Fact]
        public async Task TeamHasDeletedCurrentUser_TeamDoesntContainsInResult()
        {
            // Arrange
            var deletedCurrentUserId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var team = CreateTeam();
            AddUser(team, deletedCurrentUserId);
            DeleteUser(team, deletedCurrentUserId);
            AddUser(team, userId);

            PutTeamsToMock(team);

            // Act
            var result = await GetUsersByTeamsContainsUser(deletedCurrentUserId);

            // Assert
            Assert.DoesNotContain(team.Id, result.Keys);
        }

        [Fact]
        public async Task NotTeamsWithCurrentUser_EmptyResult()
        {
            // Arrange
            var currentUserId = Guid.NewGuid();

            var team = CreateTeam();

            PutTeamsToMock(team);

            // Act
            var result = await GetUsersByTeamsContainsUser(currentUserId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task TeamHasDeletedUser_DeletedUserNotContains()
        {
            // Arrange
            var currentUserId = Guid.NewGuid();
            var deletedUserId = Guid.NewGuid();

            var team = CreateTeam();
            AddUser(team, currentUserId);
            AddUser(team, deletedUserId);
            DeleteUser(team, deletedUserId);

            PutTeamsToMock(team);

            // Act
            var result = await GetUsersByTeamsContainsUser(currentUserId);

            // Assert
            Assert.Contains(deletedUserId, result[team.Id]);
        }

        [Fact]
        public async Task TeamHasActiveUser_ActiveUserContains()
        {
            // Arrange
            var currentUserId = Guid.NewGuid();
            var activeUserId = Guid.NewGuid();

            var team = CreateTeam();
            AddUser(team, currentUserId);
            AddUser(team, activeUserId);

            PutTeamsToMock(team);

            // Act
            var result = await GetUsersByTeamsContainsUser(currentUserId);

            // Assert
            Assert.Contains(activeUserId, result[team.Id]);
        }

        [Fact]
        public async Task TeamHasCurrentUser_CurrentUserContains()
        {
            // Arrange
            var currentUserId = Guid.NewGuid();

            var team = CreateTeam();
            AddUser(team, currentUserId);

            PutTeamsToMock(team);

            // Act
            var result = await GetUsersByTeamsContainsUser(currentUserId);

            // Assert
            Assert.Contains(currentUserId, result[team.Id]);
        }

        private async Task<Dictionary<Guid, Guid[]>> GetUsersByTeamsContainsUser(Guid userId)
        {
            return await teamsRepository.GetUsersByTeamsContainsUser(userId);
        }

        private void AddUser(Team team, Guid userId)
        {
            var userIdsOfTeam = team.Users
                 .Where(userTask => !userTask.IsDeleted)
                 .Select(userTask => userTask.UserId)
                 .ToList();
            userIdsOfTeam.Add(userId);
            team.UpdateUsers(userIdsOfTeam);
        }

        private void DeleteUser(Team team, Guid userId)
        {
            var userIdsOfTeam = team.Users
                 .Select(userTask => userTask.UserId)
                 .ToList();
            userIdsOfTeam.Remove(userId);
            team.UpdateUsers(userIdsOfTeam);
        }

        private void PutTeamsToMock(params Team[] teams)
        {
            getQueryableQueryMock
               .Setup(query => query.Execute<Team>())
               .Returns(MoqUtils.GetMockedQueryable(teams));
        }

        private static Team CreateTeam()
        {
            return new Team($"TeamName_{Guid.NewGuid()}");
        }
    }
}
