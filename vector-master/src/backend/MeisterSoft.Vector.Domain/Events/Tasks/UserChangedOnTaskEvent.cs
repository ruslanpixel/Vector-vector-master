using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class UserChangedOnTaskEvent : DomainEvent
    {
        public Guid MarkTaskId { get; }

        public Guid OldPerformerId { get; }

        public Guid NewPerformerId { get; }

        public Guid OldUserTaskId { get; }

        public Guid NewUserTaskId { get; }

        public UserChangedOnTaskEvent(
            Guid markTaskId,
            Guid oldPerformerId,
            Guid newPerformerId,
            Guid oldUserTaskId,
            Guid newUserTaskId)
        {
            MarkTaskId = markTaskId;
            OldPerformerId = oldPerformerId;
            NewPerformerId = newPerformerId;
            OldUserTaskId = oldUserTaskId;
            NewUserTaskId = newUserTaskId;
        }
    }
}
