using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Infrastructure.Queries
{
    public interface IExistsQuery
    {
        Task<bool> ExecuteAsync<TEntity>(Guid id) where TEntity : Entity;
        Task<bool> ExecuteAsync<TEntity>(IEnumerable<Guid> ids) where TEntity : Entity;
    }
}
