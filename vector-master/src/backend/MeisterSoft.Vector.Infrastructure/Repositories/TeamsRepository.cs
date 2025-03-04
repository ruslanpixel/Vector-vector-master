using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class TeamsRepository : ITeamsRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public TeamsRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<IEnumerable<Guid>> GetUserIdsByTeamId(Guid teamId)
        {
            return await _getQueryableQuery.Execute<UserTeam>()
                 .Where(ut => ut.TeamId == teamId)
                 .Select(ut => ut.UserId)
                 .ToArrayAsync();
        }

        public async Task<IEnumerable<Guid>> GetTeamIdsWithUserId(Guid userId)
        {
            return await _getQueryableQuery.Execute<UserTeam>()
                .Where(ut => ut.UserId == userId)
                .Select(ut => ut.TeamId)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<Guid>> GetMyUserIdsWithMe(Guid userId)
        {
            return await _getQueryableQuery.Execute<Team>()
                 .Where(ut => ut.Users.Select(x => x.UserId).Contains(userId))
                 .SelectMany(ut => ut.Users)
                 .Select(u => u.UserId)
                 .Distinct()
                 .ToArrayAsync();
        }

        public async Task<IEnumerable<Guid>> GetMyAndOldUserIdsWithMe(Guid userId)
        {
            return await _getQueryableQuery.Execute<Team>()
                .IgnoreQueryFilters()
                .Where(ut => ut.Users.Select(x => x.UserId).Contains(userId))
                .SelectMany(ut => ut.Users)
                .Select(u => u.UserId)
                .Distinct()
                .ToArrayAsync();
        }

        public async Task<IEnumerable<Guid>> GetTeamIdsWithOldUserId(Guid userId)
        {
            return await _getQueryableQuery.Execute<Team>()
                .IgnoreQueryFilters()
                .Where(t => t.Users.Select(u => u.UserId).Contains(userId))
                .Select(t => t.Id)
                .ToArrayAsync();
        }

        public async Task<bool> ContainsUserInTeam(Guid userId, Guid teamId)
        {
            return await _getQueryableQuery.Execute<UserTeam>()
                .AnyAsync(userTeam => userTeam.TeamId == teamId && userTeam.UserId == userId);
        }

        public async Task<Dictionary<Guid, Guid[]>> GetUsersByTeamsContainsUser(Guid userId)
        {
            var userTeams = await _getQueryableQuery.Execute<Team>()
                .Where(team => team.Users.Where(userTeam => userTeam.IsDeleted == false)
                    .Any(userTeam => userTeam.UserId == userId))
                .SelectMany(team => team.Users)
                .Select(userTeam => new
                {
                    userTeam.UserId,
                    userTeam.TeamId,
                })
                .Distinct()
                .ToArrayAsync();

            return userTeams.GroupBy(userTeam => userTeam.TeamId)
               .ToDictionary(group => group.Key, group => group.Select(a => a.UserId).ToArray());
        }

        public async Task<string> GetTeamName(Guid teamId)
        {
            return await _getQueryableQuery.Execute<Team>()
                .Where(team => team.Id == teamId)
                .Select(team => team.Name)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Guid>> GetUserIds(Guid teamId)
        {
            return await _getQueryableQuery.Execute<UserTeam>()
               .Where(userTeam => userTeam.TeamId == teamId)
               .Select(userTeam => userTeam.UserId)
               .ToArrayAsync();
        }
    }
}
