using MeisterSoft.Vector.Domain.Events.Base;
using MeisterSoft.Vector.Domain.Marks;
using System;

namespace MeisterSoft.Vector.Domain.Events.Tasks
{
    public sealed class NewTaskToReviewEvent : DomainEvent
    {
        public Guid TaskId { get; }

        public Guid IterationId { get; }

        public CheckListRole CheckingRole { get; }

        public DateTimeOffset Date { get; }

        public NewTaskToReviewEvent(
            Guid taskId,
            Guid iterationId,
            CheckListRole checkingRole,
            DateTimeOffset date)
        {
            TaskId = taskId;
            IterationId = iterationId;
            CheckingRole = checkingRole;
            Date = date;
        }
    }
}
