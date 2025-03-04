using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Extensions
{
    public static class EntityExtensions
    {
        public static IReadOnlyCollection<Guid> UpdateRelations<TEntity, TEntityRelation>(
               this TEntity entity,
               Func<TEntity, ICollection<TEntityRelation>> relationsCollectionSelector,
               Func<TEntityRelation, Guid> secondEntityIdSelector,
               Func<Guid, TEntityRelation> relationFactory,
               IEnumerable<Guid> secondEntityIds)
                   where TEntity : Entity
                   where TEntityRelation : Entity, IEntityRelation
        {
            ICollection<TEntityRelation> relations = relationsCollectionSelector(entity);

            Guid[] secondIdsToDelete = relations
                .Select(relation => secondEntityIdSelector(relation))
                .Except(secondEntityIds)
                .ToArray();

            foreach (var secondIdToDelete in secondIdsToDelete)
                relations.First(u => secondEntityIdSelector(u) == secondIdToDelete).Delete();

            var addedEntityIds = new List<Guid>();

            foreach (var secondEntityId in secondEntityIds)
            {
                var relation = relations
                    .FirstOrDefault(rel => secondEntityIdSelector(rel) == secondEntityId);

                if (relation == null)
                {
                    addedEntityIds.Add(secondEntityId);
                    relation = relationFactory(secondEntityId);
                    relations.Add(relation);
                    continue;
                }

                if (relation.IsDeleted)
                {
                    relation.Recovery();
                }
            }

            return addedEntityIds;
        }

        //todo: Возможно переделать на CreateOrRecoveryRelations
        public static void CreateRelations<TEntity, TEntityRelation>(
            this TEntity entity,
            Func<TEntity, ICollection<TEntityRelation>> relationsCollectionSelector,
            Func<TEntityRelation, Guid> secondEntityIdSelector,
            Func<Guid, TEntityRelation> relationFactory,
            IEnumerable<Guid> secondEntityIds)
                where TEntity : Entity
                where TEntityRelation : Entity, IEntityRelation
        {
            var relations = relationsCollectionSelector(entity);

            foreach (var secondEntityId in secondEntityIds)
            {
                var relation = relations
                    .Where(dr => !dr.IsDeleted)
                    .FirstOrDefault(rel => secondEntityIdSelector(rel) == secondEntityId);

                if (relation != null)
                    continue;

                relation = relationFactory(secondEntityId);
                relations.Add(relation);
            }
        }

        public static IEnumerable<TEntityRelation> DeleteRelations<TEntity, TEntityRelation>(
            this TEntity entity,
            Func<TEntity, ICollection<TEntityRelation>> relationsCollectionSelector,
            Func<TEntityRelation, Guid> secondEntityIdSelector,
            IEnumerable<Guid> secondEntityIds)
                where TEntity : Entity
                where TEntityRelation : Entity, IEntityRelation
        {
            var relations = relationsCollectionSelector(entity);

            List<TEntityRelation> deletedRelations = new List<TEntityRelation>();
            foreach (var secondEntityId in secondEntityIds)
            {
                var relation = relations
                    .Where(dr => !dr.IsDeleted)
                    .FirstOrDefault(rel => secondEntityIdSelector(rel) == secondEntityId);

                if (relation == null)
                    continue;

                relation.Delete();

                deletedRelations.Add(relation);
            }

            return deletedRelations;
        }
    }
}
