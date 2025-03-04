using System;
using System.IO;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.Attachments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;

namespace MeisterSoft.Vector.Application.Commands.Attachments
{
    public class UploadAttachmentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IAttachmentContentsRepository _attachmentContentsRepository;
        private readonly ICurrentUserStorage _currentUserStorage;

        public UploadAttachmentCommand(
            IGetByIdQuery getByIdQuery,
            IAttachmentContentsRepository attachmentContentsRepository,
            ICurrentUserStorage currentUserStorage)
        {
            _getByIdQuery = getByIdQuery;
            _attachmentContentsRepository = attachmentContentsRepository;
            _currentUserStorage = currentUserStorage;
        }

        public async Task<AttachmentModel> ExecuteAsync(Guid iterationCommentId, IFormFile file)
        {
            var iterationComment = await _getByIdQuery.ExecuteAsync<IterationComment>(iterationCommentId,
                $"{nameof(IterationComment.Iteration)}",
                $"{nameof(IterationComment.Attachments)}");

            if (iterationComment == null)
                throw new EntityNotFoundException<IterationComment>(iterationCommentId);

            string name = file.FileName;
            long size = file.Length;
            string contentType = file.ContentType;

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var attachment = iterationComment.AddAttachment(name, size, contentType, currentUserId);

            using (Stream steam = file.OpenReadStream())
                await _attachmentContentsRepository.AddAttachmentContent(attachment.Id, steam);

            return new AttachmentModel(attachment);
        }
    }
}
