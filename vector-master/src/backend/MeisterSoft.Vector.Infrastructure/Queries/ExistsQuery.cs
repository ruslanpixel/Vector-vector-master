using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Queries
{
    public sealed class ExistsQuery : IExistsQuery
    {
        private readonly DefaultContext _context;

        public ExistsQuery(DefaultContext context)
        {
            _context = context;
        }

        public async Task<bool> ExecuteAsync<TEntity>(Guid id) where TEntity : Entity
        {
            return await _context.Set<TEntity>()
                .Where(e => !e.IsDeleted)
                .AnyAsync(e => e.Id == id);
        }

        public async Task<bool> ExecuteAsync<TEntity>(IEnumerable<Guid> ids) where TEntity : Entity
        {
            return await _context.Set<TEntity>()
                .Where(e => !e.IsDeleted)
                .AnyAsync(e => ids.Contains(e.Id));
        }
    }
}
