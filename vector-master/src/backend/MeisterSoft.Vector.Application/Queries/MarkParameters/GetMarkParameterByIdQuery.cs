using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.MarkParameters
{
    public sealed class GetMarkParameterByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;

        public GetMarkParameterByIdQuery(IGetByIdQuery getByIdQuery)
        {
            _getByIdQuery = getByIdQuery;
        }

        public async Task<MarkParameterModel> ExecuteAsync(Guid markParameterId)
        {
            var markParameter = await _getByIdQuery.ExecuteAsync<MarkParameter>(markParameterId);
            if (markParameter == null || markParameter.IsDeleted)
                throw new EntityNotFoundException<MarkParameter>(markParameterId);

            return new MarkParameterModel(markParameter);
        }
    }
}
