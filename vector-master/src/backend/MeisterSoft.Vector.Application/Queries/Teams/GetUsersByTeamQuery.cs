using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Teams
{
    public class GetUsersByTeamQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetUsersByTeamQuery(
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Guid[]> ExecuteAsync(Guid teamId)
        {
            if (await _existsQuery.ExecuteAsync<Team>(teamId) == false)
                throw new EntityNotFoundException<Team>(teamId);

            return await _getQueryableQuery.Execute<UserTeam>()
                .Where(ut => ut.TeamId == teamId)
                .Select(ut => ut.UserId)
                .ToArrayAsync();
        }
    }
}
