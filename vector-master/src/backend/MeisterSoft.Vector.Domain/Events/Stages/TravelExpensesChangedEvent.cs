using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Stages
{
    public class TravelExpensesChangedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public decimal TravelExpenses { get; }

        public TravelExpensesChangedEvent(Guid stageId, Guid projectId, decimal travelExpenses)
        {
            StageId = stageId;
            ProjectId = projectId;
            TravelExpenses = travelExpenses;
        }
    }
}
