using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    //todo: проработать добавление и удаление 
    public sealed class AggregateSaver : IAggregateSaver
    {
        private readonly DefaultContext _context;

        public AggregateSaver(DefaultContext context)
        {
            _context = context;
        }

        public async Task Save<TEntity>(TEntity entity) where TEntity : Entity
        {
            await _context.SaveChangesAsync();
        }

        public async Task Save<TEntity>(IEnumerable<TEntity> entities) where TEntity : Entity
        {
            await _context.SaveChangesAsync();
        }
    }
}
