using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.StageMarks
{
    public sealed class StageMarkCreatedEvent : DomainEvent
    {
        public Guid WhoCreatedMarkUserId { get; }

        public Guid StageMarkId { get; }

        public DateTimeOffset Date { get; }

        public StageMarkCreatedEvent(
            Guid whoCreatedMarkUserId,
            Guid stageMarkId,
            DateTimeOffset date)
        {
            WhoCreatedMarkUserId = whoCreatedMarkUserId;
            StageMarkId = stageMarkId;
            Date = date;
        }
    }
}
