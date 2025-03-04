using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.DateComments;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class DateCommentsClientExtensions
    {
        public static async Task<Response<DateCommentModel>> CreateComment(this DateCommentsClient dateCommentsClient,
            Guid userTaskId, DateTime date, string text)
        {
            var createDateCommentModel = new CreateDateCommentModel
            {
                UserTaskId = userTaskId,
                Date = date,
                Text = text
            };

            return await dateCommentsClient.CreateComment(createDateCommentModel);
        }
    }
}
