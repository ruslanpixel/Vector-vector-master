using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class UserAssigendToTaskEvent : DomainEvent
    {
        public Guid WhoAssignedUserId { get; }

        public Guid TaskId { get; }

        public Guid UserId { get; }

        public DateTimeOffset Date { get; }

        public UserAssigendToTaskEvent(
            Guid whoAssignedUserId,
            Guid taskId,
            Guid userId,
            DateTimeOffset date)
        {
            WhoAssignedUserId = whoAssignedUserId;
            TaskId = taskId;
            UserId = userId;
            Date = date;
        }
    }
}
