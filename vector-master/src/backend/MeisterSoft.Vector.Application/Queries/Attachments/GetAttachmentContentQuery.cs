using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Infrastructure.Repositories;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Attachments
{
    public class GetAttachmentContentQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IAttachmentContentsRepository _attachmentContentsRepository;

        public GetAttachmentContentQuery(
            IGetByIdQuery getByIdQuery,
            IAttachmentContentsRepository attachmentContentsRepository)
        {
            _getByIdQuery = getByIdQuery;
            _attachmentContentsRepository = attachmentContentsRepository;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid attachmentId)
        {
            var attachment = await _getByIdQuery.ExecuteAsync<Attachment>(attachmentId);

            if (attachment == null)
                throw new EntityNotFoundException<Attachment>(attachmentId);

            Stream stream = await _attachmentContentsRepository.GetAttachmentContent(attachmentId);

            return (fileName: attachment.Name, stream: stream);
        }
    }
}
