using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.IterationComments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Queries.IterationComments
{
    public class GetIterationCommentByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetIterationCommentByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<IterationCommentModel> ExecuteAsync(Guid iterationCommentId)
        {
            var iterationComment = await _getByIdQuery.ExecuteAsync<IterationComment>(iterationCommentId,
                $"{nameof(IterationComment.Attachments)}",
                $"{nameof(IterationComment.Iteration)}");

            if (iterationComment == null)
                throw new EntityNotFoundException<IterationComment>(iterationCommentId);

            return new IterationCommentModel(iterationComment);
        }
    }
}
