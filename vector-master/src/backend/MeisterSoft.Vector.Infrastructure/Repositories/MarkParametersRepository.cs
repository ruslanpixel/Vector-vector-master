using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class MarkParametersRepository : IMarkParametersRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public MarkParametersRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<Guid> GetMarkIdByMarkParameterId(Guid markParameterId)
        {
            return await _getQueryableQuery.Execute<MarkParameter>()
                .Where(markParameter => markParameter.Id == markParameterId)
                .Select(markParameter => markParameter.MarkId)
                .FirstOrDefaultAsync();
        }

        public async Task<TProjection[]> GetMarkParametersByMark<TProjection>(Guid markId,
            Expression<Func<MarkParameter, TProjection>> projectionSelector,
            Expression<Func<MarkParameter, bool>> condition = null)
        {
            var query = _getQueryableQuery.Execute<MarkParameter>()
                .Where(markParameter => markParameter.MarkId == markId);

            if (condition != null)
                query = query.Where(condition);

            return await query
                .Select(projectionSelector)
                .ToArrayAsync();
        }
    }
}
