using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class UserDetachedFromTaskEvent : DomainEvent
    {
        public Guid MarkTaskId { get; }

        public Guid OldPerformerId { get; }

        public Guid UserTaskId { get; }

        public UserDetachedFromTaskEvent(Guid markTaskId, Guid oldPerformerId, Guid userTaskId)
        {
            MarkTaskId = markTaskId;
            OldPerformerId = oldPerformerId;
            UserTaskId = userTaskId;
        }
    }
}
