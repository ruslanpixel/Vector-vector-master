using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Incomes
{
    public sealed class IncomeAmountChangedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public Guid IncomeId { get; }

        public decimal Amount { get; }

        public IncomeAmountChangedEvent(Guid stageId, Guid projectId, Guid incomeId, decimal amount)
        {
            StageId = stageId;
            ProjectId = projectId;
            IncomeId = incomeId;
            Amount = amount;
        }
    }
}
