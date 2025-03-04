using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class MarkTaskDescriptionChangedEvent : DomainEvent
    {
        public Guid MarkTaskId { get; }

        public string OldDescription { get; }

        public string NewDescription { get; }

        public MarkTaskDescriptionChangedEvent(Guid markTaskId, string oldDescription, string newDescription)
        {
            MarkTaskId = markTaskId;
            OldDescription = oldDescription;
            NewDescription = newDescription;
        }
    }
}
