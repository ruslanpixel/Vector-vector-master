using System;

namespace MeisterSoft.Vector.Domain.Events.Base
{
    public interface IDomainEventMetadata
    {
        Guid UserId { get; }

        DateTimeOffset Date { get; }

        void SetMetaData(Guid userId, DateTimeOffset date);
    }
}
