using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.MarkParameters
{
    public sealed class GetMarkParametersByMarkQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly OriginalMarkResolver _originalMarkResolver;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetMarkParametersByMarkQuery(
            IExistsQuery existsQuery,
            OriginalMarkResolver originalMarkResolver,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _originalMarkResolver = originalMarkResolver;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<MarkParameterModel[]> ExecuteAsync(Guid markOrPartMarkId)
        {
            if (await _existsQuery.ExecuteAsync<Mark>(markOrPartMarkId) == false)
                throw new EntityNotFoundException<Mark>(markOrPartMarkId);

            var originalMarkId = await _originalMarkResolver.GetSelfOrParentMarkId(markOrPartMarkId);

            var markParameters = await _getQueryableQuery.Execute<MarkParameter>()
                .AsNoTracking()
                .Where(markParameter => markParameter.MarkId == originalMarkId)
                .OrderBy(markParameter => markParameter.CreatedDate)
                .ToArrayAsync();

            return markParameters
                .Select(markParameter => new MarkParameterModel(markParameter))
                .ToArray();
        }
    }
}
