using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Expenses
{
    public sealed class ExpenseDeletedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public Guid ExpenseId { get; }

        public ExpenseDeletedEvent(Guid projectId, Guid stageId, Guid expenseId)
        {
            ProjectId = projectId;
            StageId = stageId;
            ExpenseId = expenseId;
        }
    }
}
