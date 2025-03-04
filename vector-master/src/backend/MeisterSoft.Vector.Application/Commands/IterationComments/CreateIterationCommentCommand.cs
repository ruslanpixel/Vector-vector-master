using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.IterationComments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Commands.IterationComments
{
    public class CreateIterationCommentCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public CreateIterationCommentCommand(
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<IterationCommentModel> ExecuteAsync(CreateIterationCommentModel createIterationCommentModel)
        {
            Guid iterationId = createIterationCommentModel.IterationId.Value;
            string text = createIterationCommentModel.Text;

            var iteration = await _getByIdQuery.ExecuteAsync<Iteration>(iterationId,
               nameof(Iteration.Comments));

            if (iteration == null)
                throw new EntityNotFoundException<Iteration>(iterationId);

            var createdComment = iteration.AddComment(text);

            await _updateCommand.ExecuteAsync(iteration);

            return new IterationCommentModel(createdComment);
        }
    }
}
