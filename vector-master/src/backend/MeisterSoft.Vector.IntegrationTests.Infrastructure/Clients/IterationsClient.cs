using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class IterationsClient : BaseClient
    {
        public IterationsClient(HttpClientFacade client) : base(client, "iterations")
        {

        }

        public async Task<Response<IterationModel>> GetIterationById(Guid iterationId)
        {
            return await Get<IterationModel>($"{iterationId}");
        }

        public async Task<Response> SetApprovingStatus(Guid iterationId, IterationApprovingStatus approvingStatus)
        {
            return await Post($"{iterationId}/approving", approvingStatus);
        }

        public async Task<Response> SetCheckListItem(Guid iterationId, SetCheckListItemModel setCheckListItemModel)
        {
            return await Post($"{iterationId}/check-list-item", setCheckListItemModel);
        }
    }
}
