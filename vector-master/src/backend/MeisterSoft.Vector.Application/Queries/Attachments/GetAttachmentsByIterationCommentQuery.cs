using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Attachments;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.Attachments
{
    public class GetAttachmentsByIterationCommentQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAttachmentsByIterationCommentQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<AttachmentModel[]> ExecuteAsync(Guid iterationCommentId)
        {
            var attachments = await _getQueryableQuery.Execute<Attachment>()
                .Where(a => a.IterationCommentId == iterationCommentId)
                .AsNoTracking()
                .ToArrayAsync();

            return attachments
                .Select(a => new AttachmentModel(a))
                .ToArray();
        }
    }
}
