using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Incomes
{
    public sealed class IncomeDeletedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public Guid IncomeId { get; }

        public IncomeDeletedEvent(Guid stageId, Guid projectId, Guid incomeId)
        {
            StageId = stageId;
            ProjectId = projectId;
            IncomeId = incomeId;
        }
    }
}
