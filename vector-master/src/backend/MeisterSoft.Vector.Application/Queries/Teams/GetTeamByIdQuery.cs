using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Teams
{
    public sealed class GetTeamByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetTeamByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<TeamModel> ExecuteAsync(Guid teamId)
        {
            var team = await _getByIdQuery.ExecuteAsync<Team>(teamId,
                $"{nameof(Team.Users)}");

            if (team == null)
                throw new EntityNotFoundException<Team>(teamId);

            return new TeamModel
            {
                Id = team.Id,
                Name = team.Name
            };
        }
    }
}
