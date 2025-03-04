using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public static class ClientsWrapperExtensions
    {
        public static async Task<Guid> CreateTeamWithUsers(this ClientsWrapper vectorApi, params Guid[] userIds)
        {
            Guid teamId = await vectorApi.Teams.CreateTeam().Id();
            await vectorApi.Teams.UpdateUsersInTeam(teamId, userIds);

            return teamId;
        }
    }
}
