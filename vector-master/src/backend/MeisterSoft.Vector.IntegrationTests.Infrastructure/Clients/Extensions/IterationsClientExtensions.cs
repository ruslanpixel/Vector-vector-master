using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class IterationsClientExtensions
    {
        public static async Task<Response> SetCheckListItem(this IterationsClient iterationsClient,
            Guid iterationId, int index, bool value)
        {
            return await iterationsClient.SetCheckListItem(iterationId, new SetCheckListItemModel
            {
                Index = index,
                Value = value
            });
        }
    }
}
