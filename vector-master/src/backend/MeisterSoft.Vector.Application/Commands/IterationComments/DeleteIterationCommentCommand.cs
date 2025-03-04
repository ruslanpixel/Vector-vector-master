using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.IterationComments
{
    public class DeleteIterationCommentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IUpdateCommand _updateCommand;
        private readonly IAttachmentContentsRepository _attachmentContentsRepository;

        public DeleteIterationCommentCommand(
            IGetByIdQuery getByIdQuery,
            ICurrentUserStorage currentUserStorage,
            IUpdateCommand updateCommand,
            IAttachmentContentsRepository attachmentContentsRepository)
        {
            _getByIdQuery = getByIdQuery;
            _currentUserStorage = currentUserStorage;
            _updateCommand = updateCommand;
            _attachmentContentsRepository = attachmentContentsRepository;
        }

        public async Task ExecuteAsync(Guid iterationCommentId)
        {
            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var iterationComment = await _getByIdQuery.ExecuteAsync<IterationComment>(iterationCommentId);
            if (iterationComment == null)
                throw new EntityNotFoundException<IterationComment>(iterationCommentId);

            var iteration = await _getByIdQuery.ExecuteAsync<Iteration>(iterationComment.IterationId,
                $"{nameof(Iteration.Comments)}.{nameof(IterationComment.Attachments)}");

            var deletedAttachmentIds = iteration.DeleteComment(iterationCommentId, currentUserId);

            await _updateCommand.ExecuteAsync(iteration);

            await _attachmentContentsRepository.DeleteManyAttachmentContents(deletedAttachmentIds);
        }
    }
}
