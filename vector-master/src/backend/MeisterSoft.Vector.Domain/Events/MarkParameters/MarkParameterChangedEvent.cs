using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.MarkParameters
{
    public sealed class MarkParameterChangedEvent : DomainEvent, IScopeDomainEvent
    {
        public Guid MarkId { get; }

        public Guid MarkParameterId { get; }

        public MarkParameterChangedEvent(Guid markId, Guid markParameterId)
        {
            MarkId = markId;
            MarkParameterId = markParameterId;
        }
    }
}
