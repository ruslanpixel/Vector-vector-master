using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events
{
    public sealed class RelationsToDocumentsDeletedEvent : DomainEvent
    {
        public Guid[] DocumentIds { get; }

        public RelationsToDocumentsDeletedEvent(Guid[] documentIds)
        {
            DocumentIds = documentIds;
        }
    }
}
