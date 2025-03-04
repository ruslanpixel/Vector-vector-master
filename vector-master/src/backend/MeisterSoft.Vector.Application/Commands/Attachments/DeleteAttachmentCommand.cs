using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Attachments
{
    public class DeleteAttachmentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IAttachmentContentsRepository _attachmentContentsRepository;
        private readonly ICurrentUserStorage _currentUserStorage;

        public DeleteAttachmentCommand(
            IGetByIdQuery getByIdQuery,
            IAttachmentContentsRepository attachmentContentsRepository,
            ICurrentUserStorage currentUserStorage)
        {
            _getByIdQuery = getByIdQuery;
            _attachmentContentsRepository = attachmentContentsRepository;
            _currentUserStorage = currentUserStorage;
        }

        public async Task ExecuteAsync(Guid iterationCommentId, Guid attachmentId)
        {
            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var iterationComment = await _getByIdQuery.ExecuteAsync<IterationComment>(iterationCommentId,
                $"{nameof(IterationComment.Iteration)}",
                $"{nameof(IterationComment.Attachments)}");

            if (iterationComment == null)
                throw new EntityNotFoundException<IterationComment>(iterationCommentId);

            iterationComment.DeleteAttachment(attachmentId, currentUserId);

            await _attachmentContentsRepository.DeleteAttachmentContent(attachmentId);
        }
    }
}
