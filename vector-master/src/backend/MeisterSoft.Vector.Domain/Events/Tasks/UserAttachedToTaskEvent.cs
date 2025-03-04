using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class UserAttachedToTaskEvent : DomainEvent
    {
        public Guid MarkTaskId { get; }

        public Guid NewPerformerId { get; }

        public Guid UserTaskId { get; }

        public UserAttachedToTaskEvent(Guid markTaskId, Guid newPerformerId, Guid userTaskId)
        {
            MarkTaskId = markTaskId;
            NewPerformerId = newPerformerId;
            UserTaskId = userTaskId;
        }
    }
}
