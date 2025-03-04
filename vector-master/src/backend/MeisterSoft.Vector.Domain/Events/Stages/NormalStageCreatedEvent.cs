using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Stages
{
    public sealed class NormalStageCreatedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public decimal WorkingGroupCosts { get; }

        public decimal TravelExpenses { get; }

        public decimal Cost { get; }

        public NormalStageCreatedEvent(
             Guid projectId,
             Guid stageId,
             decimal workingGroupCosts,
             decimal travelExpenses,
             decimal cost)
        {
            StageId = stageId;
            WorkingGroupCosts = workingGroupCosts;
            TravelExpenses = travelExpenses;
            Cost = cost;
            ProjectId = projectId;
        }
    }
}
