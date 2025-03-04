using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Extensions
{
    public static class EntityValidateExtensions
    {
        public static void ValidateAllIdsExists<TEntity>(this IEnumerable<TEntity> entities, IEnumerable<Guid> entityIds)
                  where TEntity : Entity
        {
            Guid[] receivedEntityIds = entities
                .Select(m => m.Id)
                .ToArray();

            foreach (var entityId in entityIds)
            {
                if (receivedEntityIds.Contains(entityId) == false)
                    throw new EntityNotFoundException<TEntity>(entityId);
            }
        }
    }
}
