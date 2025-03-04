using MeisterSoft.Common.IntegrationTests;
using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Teams;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class TeamsClient : BaseClient
    {
        public TeamsClient(HttpClientFacade client) : base(client, "teams")
        {

        }

        public async Task<Response<TeamModel>> GetTeamById(Guid teamId)
        {
            return await Get<TeamModel>($"{teamId}");
        }

        public async Task<Response<TeamModel>> CreateTeam(CreateTeamModel createTeamModel)
        {
            return await Post<TeamModel>($"", createTeamModel);
        }

        public async Task<Response> UpdateTeam(Guid teamId, UpdateTeamModel updateTeamModel)
        {
            return await Put($"{teamId}", updateTeamModel);
        }

        public async Task<Response> UpdateUsersInTeam(Guid teamId, Guid[] userIds)
        {
            return await Put($"{teamId}/users", userIds);
        }

        public async Task<Response<ShortTeamModel[]>> GetAllTeams()
        {
            return await Get<ShortTeamModel[]>($"");
        }
    }
}
