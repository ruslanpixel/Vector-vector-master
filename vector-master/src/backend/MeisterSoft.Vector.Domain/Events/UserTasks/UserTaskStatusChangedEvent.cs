using System;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.UserTasks
{
    public sealed class UserTaskStatusChangedEvent : DomainEvent
    {
        public Guid MarkTaskId { get; }

        public Guid UserTaskId { get; }

        public Guid PerformerId { get; }

        public UserTaskStatus OldStatus { get; }

        public UserTaskStatus NewStatus { get; }

        public string Message { get; }

        public bool IsAutoChange { get; }

        public UserTaskStatusChangedEvent(
            Guid markTaskId,
            Guid userTaskId,
            Guid performerId,
            UserTaskStatus oldStatus,
            UserTaskStatus newStatus,
            string message,
            bool isAutoChange)
        {
            MarkTaskId = markTaskId;
            UserTaskId = userTaskId;
            PerformerId = performerId;
            OldStatus = oldStatus;
            NewStatus = newStatus;
            Message = message;
            IsAutoChange = isAutoChange;
        }
    }
}
