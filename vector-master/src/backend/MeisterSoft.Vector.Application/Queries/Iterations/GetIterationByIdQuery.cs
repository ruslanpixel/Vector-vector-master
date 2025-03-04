using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Mappers;
using MeisterSoft.Vector.Application.Models.IterationComments;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Queries.Iterations
{
    public class GetIterationByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly CheckListMapper _checkListMapper;

        public GetIterationByIdQuery(
            IGetByIdQuery getByIdQuery,
            CheckListMapper checkListMapper)
        {
            _getByIdQuery = getByIdQuery;
            _checkListMapper = checkListMapper;
        }

        public async Task<IterationModel> ExecuteAsync(Guid iterationId)
        {
            var iteration = await _getByIdQuery.ExecuteAsync<Iteration>(iterationId,
                $"{nameof(Iteration.Comments)}.{nameof(IterationComment.Attachments)}");

            if (iteration == null)
                throw new EntityNotFoundException<Iteration>(iterationId);

            return new IterationModel
            {
                Id = iteration.Id,
                CheckList = _checkListMapper.Map(iteration.CheckList),
                ActiveStatus = iteration.ActiveStatus,
                CurrentInspectorRole = iteration.GetCurrentCheckingRole(),
                DateRange = new IterationDateRangeModel(iteration.StartDate, iteration.EndDate),
                Checks = iteration.Checks
                    .Select(check => new IterationCheckModel
                    {
                        Status = check.Status,
                        Items = check.Items.ToArray()
                    }).ToArray(),
                Comments = iteration.Comments
                    .Where(comment => !comment.IsDeleted)
                    .OrderBy(comment => comment.CreatedDate)
                    .Select(comment => new IterationCommentModel(comment))
                    .ToArray()
            };
        }
    }
}
