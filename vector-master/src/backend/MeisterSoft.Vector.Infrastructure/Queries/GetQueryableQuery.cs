using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Application.Infrastructure.Queries;

namespace MeisterSoft.Vector.Infrastructure.Queries
{
    public class GetQueryableQuery : IGetQueryableQuery
    {
        private readonly DefaultContext _context;

        public GetQueryableQuery(DefaultContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IQueryable<TEntity> Execute<TEntity>() where TEntity : Entity
        {
            return _context.Set<TEntity>().Where(e => !e.IsDeleted).AsQueryable();
        }

        public IQueryable<TEntity> Execute<TEntity>(params string[] includeProperties) where TEntity : Entity
        {
            IQueryable<TEntity> query = _context.Set<TEntity>().Where(e => !e.IsDeleted);

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }

            return query;
        }
    }
}
