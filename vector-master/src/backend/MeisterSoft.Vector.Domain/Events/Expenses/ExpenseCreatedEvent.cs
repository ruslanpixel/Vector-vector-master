using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Expenses
{
    public sealed class ExpenseCreatedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public Guid ExpenseId { get; }

        public decimal Amount { get; }

        public ExpenseCreatedEvent(Guid stageId, Guid projectId, Guid expenseId, decimal amount)
        {
            StageId = stageId;
            ProjectId = projectId;
            ExpenseId = expenseId;
            Amount = amount;
        }
    }
}
