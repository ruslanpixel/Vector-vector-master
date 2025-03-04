using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Infrastructure.Queries
{
    public interface IGetByIdQuery
    {
        Task<TEntity> ExecuteAsync<TEntity>(Guid id, params string[] includeProperties)
            where TEntity : Entity;

        Task<TEntity> ExecuteAsync<TEntity>(Guid id, bool ignoreQueryFilters, params string[] includeProperties)
           where TEntity : Entity;
    }
}
