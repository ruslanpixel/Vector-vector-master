using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.DateComments;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class DateCommentsClient : BaseClient
    {
        public DateCommentsClient(HttpClientFacade client) : base(client, "dateComments")
        {

        }

        public async Task<Response<DateCommentListModel[]>> GetComments(Guid userTaskId, DateTime date)
        {
            return await Get<DateCommentListModel[]>($"?userTaskId={userTaskId}&date={date.ToIso8601()}");
        }

        public async Task<Response<DateCommentModel>> CreateComment(CreateDateCommentModel createDateCommentModel)
        {
            return await Post<DateCommentModel>($"", createDateCommentModel);
        }
    }
}
