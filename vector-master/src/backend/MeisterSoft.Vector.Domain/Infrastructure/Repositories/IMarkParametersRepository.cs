using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IMarkParametersRepository
    {
        Task<Guid> GetMarkIdByMarkParameterId(Guid markParameterId);
        Task<TProjection[]> GetMarkParametersByMark<TProjection>(Guid markId,
            Expression<Func<MarkParameter, TProjection>> projectionSelector,
            Expression<Func<MarkParameter, bool>> condition = null);
    }
}
