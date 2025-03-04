using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Queries
{
    public sealed class GetByIdQuery : IGetByIdQuery
    {
        private readonly DefaultContext _context;

        public GetByIdQuery(DefaultContext context)
        {
            _context = context;
        }

        public async Task<TEntity> ExecuteAsync<TEntity>(Guid id, params string[] includeProperties)
            where TEntity : Entity
        {
            return await ExecuteAsync<TEntity>(id, ignoreQueryFilters: true, includeProperties);
        }

        //todo: перейти на метод без queryFilters и с проверкой на isDeleted
        public async Task<TEntity> ExecuteAsync<TEntity>(Guid id, bool ignoreQueryFilters,
            params string[] includeProperties) where TEntity : Entity
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();

            if (ignoreQueryFilters)
                query = query.IgnoreQueryFilters();

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}
