using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Exceptions
{
    public class EntityNotFoundException<TEntity> : NotFoundException where TEntity : Entity
    {
        public static readonly string entityNotFoundPattern = "{0} with id = '{1}' not found.";

        public EntityNotFoundException(Guid entityId) 
            : base(string.Format(entityNotFoundPattern, typeof(TEntity).Name, entityId))
        {

        }
    }
}
