using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Attachments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Queries.Attachments
{
    public class GetAttachmentByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetAttachmentByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<AttachmentModel> ExecuteAsync(Guid attachmentId)
        {
            var attachment = await _getByIdQuery.ExecuteAsync<Attachment>(attachmentId);

            if (attachment == null)
                throw new EntityNotFoundException<Attachment>(attachmentId);

            return new AttachmentModel(attachment);
        }
    }
}
