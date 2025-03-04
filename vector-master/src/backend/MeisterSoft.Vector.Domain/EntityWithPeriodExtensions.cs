using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain
{
    public static class EntityWithPeriodExtensions
    {
        public static void InParentPeriod<TEntity, TParentEntity>(
            this TEntity entity,
            Period period,
            Func<TEntity, TParentEntity> parentSelector)
            where TEntity : Entity
            where TParentEntity : Entity, IEntityWithPeriod
        {
            var parentPeriod = parentSelector(entity).GetPeriod();

            if (period.OutOfRange(parentPeriod))
            {
                string entityName = typeof(TEntity).Name;
                string parentEntityName = typeof(TParentEntity).Name;

                throw new OutOfParentPeriodException(
                    entityName: entityName,
                    parentEntityName: parentEntityName,
                    period: period,
                    parentPeriod: parentPeriod);
            }
        }

        public static void WiderThenLargestChildrenPeriod<TEntity, TChildrenEntity>(
            this TEntity entity,
            Period period,
            Func<TEntity, ICollection<TChildrenEntity>> childrenSelector,
            Func<TChildrenEntity, bool> condition = null)
            where TEntity : Entity
            where TChildrenEntity : Entity, IEntityWithPeriod
        {
            Period largestChildrenPeriod = entity.GetLargestChildrenPeriod(
              childrenSelector: childrenSelector,
              condition: condition);

            if (largestChildrenPeriod != null)
            {
                if (period.InRange(largestChildrenPeriod))
                {
                    string entityName = typeof(TEntity).Name;
                    string childrenCollectionEntityName = typeof(TChildrenEntity).Name;

                    throw new InLargestChildrenPeriodException(
                       entityName: entityName,
                       childrenCollectionEntityName: childrenCollectionEntityName,
                       period: period,
                       largestChildrenPeriod: largestChildrenPeriod);
                }
            }
        }

        private static Period GetLargestChildrenPeriod<TEntity, TChildrenEntity>(
            this TEntity entity,
            Func<TEntity, ICollection<TChildrenEntity>> childrenSelector,
            Func<TChildrenEntity, bool> condition = null)
            where TEntity : Entity
            where TChildrenEntity : Entity, IEntityWithPeriod
        {
            var enumerable = childrenSelector(entity)
                .Where(s => !s.IsDeleted);

            if (condition != null)
                enumerable = enumerable.Where(condition);

            var notDeletedChildren = enumerable
             .ToArray();

            if (notDeletedChildren.Any())
            {
                Period[] periods = notDeletedChildren
                    .Select(c => c.GetPeriod())
                    .ToArray();

                DateTime minStartDate = periods
                    .Select(s => s.Start)
                    .Min();
                DateTime maxEndDate = periods
                    .Select(s => s.End)
                    .Max();

                var period = new Period(minStartDate, maxEndDate);

                return period;
            }

            return null;
        }
    }
}
