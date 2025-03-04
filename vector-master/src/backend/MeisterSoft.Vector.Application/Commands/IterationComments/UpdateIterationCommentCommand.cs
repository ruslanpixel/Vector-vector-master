using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.IterationComments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.IterationComments
{
    public class UpdateIterationCommentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IUpdateCommand _updateCommand;

        public UpdateIterationCommentCommand(
            IGetByIdQuery getByIdQuery,
            ICurrentUserStorage currentUserStorage,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _currentUserStorage = currentUserStorage;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid iterationCommentId,
            UpdateIterationCommentModel updateIterationCommentModel)
        {
            string text = updateIterationCommentModel.Text;

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var iterationComment = await _getByIdQuery.ExecuteAsync<IterationComment>(iterationCommentId);
            if (iterationComment == null)
                throw new EntityNotFoundException<IterationComment>(iterationCommentId);

            var iteration = await _getByIdQuery.ExecuteAsync<Iteration>(iterationComment.IterationId,
               nameof(Iteration.Comments));

            iteration.ChangeCommentText(iterationCommentId, text, currentUserId);

            await _updateCommand.ExecuteAsync(iterationComment);
        }
    }
}
