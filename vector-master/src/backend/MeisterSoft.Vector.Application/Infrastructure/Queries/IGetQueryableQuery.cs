using System.Linq;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Application.Infrastructure.Queries
{
    public interface IGetQueryableQuery
    {
        IQueryable<TEntity> Execute<TEntity>() where TEntity : Entity;
        IQueryable<TEntity> Execute<TEntity>(params string[] includeProperties) where TEntity : Entity;
    }
}
