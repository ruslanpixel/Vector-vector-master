using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class MarkTaskPeriodChangedEvent : DomainEvent
    {
        public Guid MarkTaskId { get; }

        public Period OldPeriod { get; }

        public Period NewPeriod { get; }

        public MarkTaskPeriodChangedEvent(Guid markTaskId, Period oldPeriod, Period newPeriod)
        {
            MarkTaskId = markTaskId;
            OldPeriod = oldPeriod;
            NewPeriod = newPeriod;
        }
    }
}
