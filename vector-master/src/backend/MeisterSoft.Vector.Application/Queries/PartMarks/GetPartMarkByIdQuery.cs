using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.PartMarks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.PartMarks
{
    public class GetPartMarkByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetPartMarkByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<PartMarkModel> ExecuteAsync(Guid partMarkId)
        {
            var partMark = await _getByIdQuery.ExecuteAsync<Mark>(partMarkId);

            if (partMark == null || partMark.IsPartMark() == false)
                throw new EntityNotFoundException<Mark>(partMarkId);

            return new PartMarkModel(partMark);
        }
    }
}
