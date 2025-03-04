using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class TeamsClientExtensions
    {
        public static async Task<Response<TeamModel>> CreateTeam(this TeamsClient teamsClient)
        {
            CreateTeamModel team = ModelFactory.Create<CreateTeamModel>();

            return await teamsClient.CreateTeam(team);
        }
    }
}
