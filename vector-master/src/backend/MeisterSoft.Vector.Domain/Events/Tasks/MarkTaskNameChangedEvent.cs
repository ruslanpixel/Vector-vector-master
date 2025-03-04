using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class MarkTaskNameChangedEvent : DomainEvent
    {
        public Guid MarkTaskId { get; }

        public string OldName { get; }

        public string NewName { get; }

        public MarkTaskNameChangedEvent(Guid markTaskId, string oldName, string newName)
        {
            MarkTaskId = markTaskId;
            OldName = oldName;
            NewName = newName;
        }
    }
}
