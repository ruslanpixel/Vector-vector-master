using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.IterationComments;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class IterationCommentsClient : BaseClient
    {
        public IterationCommentsClient(HttpClientFacade client) : base(client, "iterationComments")
        {

        }

        public async Task<Response<IterationCommentModel>> GetIterationCommentById(Guid iterationCommentId)
        {
            return await Get<IterationCommentModel>($"{iterationCommentId}");
        }

        public async Task<Response<IterationCommentModel>> CreateIterationComment(
            CreateIterationCommentModel createIterationCommentModel)
        {
            return await Post<IterationCommentModel>($"", createIterationCommentModel);
        }

        public async Task<Response> UpdateIterationComment(Guid iterationCommentId,
            UpdateIterationCommentModel updateIterationCommentModel)
        {
            return await Put($"{iterationCommentId}", updateIterationCommentModel);
        }

        public async Task<Response> DeleteIterationComment(Guid iterationCommentId)
        {
            return await Delete($"{iterationCommentId}");
        }
    }
}
