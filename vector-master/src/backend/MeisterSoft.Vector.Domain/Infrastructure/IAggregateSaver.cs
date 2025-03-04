using MeisterSoft.Vector.Domain.Entities.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure
{
    public interface IAggregateSaver
    {
        Task Save<TEntity>(TEntity entity) where TEntity : Entity;
        Task Save<TEntity>(IEnumerable<TEntity> entities) where TEntity : Entity;
    }
}
