using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Teams;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.Teams
{
    public sealed class GetAllTeamsQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllTeamsQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<ShortTeamModel[]> ExecuteAsync()
        {
            return await _getQueryableQuery.Execute<Team>()
                .Select(team => new ShortTeamModel
                {
                    Id = team.Id,
                    Name = team.Name,
                    UsersCount = team.Users.Count()
                })
                .ToArrayAsync();
        }
    }
}
