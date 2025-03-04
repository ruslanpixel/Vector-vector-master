using System;

namespace MeisterSoft.Vector.Domain.Events.Base
{
    public abstract class DomainEvent : IDomainEventMetadata
    {
        public Guid UserId { get; private set; }

        public DateTimeOffset Date { get; private set; }

        void IDomainEventMetadata.SetMetaData(Guid userId, DateTimeOffset date)
        {
            UserId = userId;
            Date = date;
        }
    }
}
