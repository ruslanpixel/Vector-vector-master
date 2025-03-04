using MeisterSoft.Common;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Validators
{
    public class UniqueAndExistEntitiesValidator
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public UniqueAndExistEntitiesValidator(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task Validate<TEntity>(IEnumerable<Guid> entityIds) where TEntity : Entity
        {
            if (entityIds.HasDublicates())
                throw new BadRequestException($"{nameof(TEntity)} ids must be unique.");

            int existingEntitiesCount = await _getQueryableQuery.Execute<TEntity>()
                .Where(team => entityIds.Contains(team.Id))
                .CountAsync();

            if (existingEntitiesCount != entityIds.Count())
                throw new BadRequestException($"One or more {nameof(TEntity)} were not found.");
        }
    }
}
