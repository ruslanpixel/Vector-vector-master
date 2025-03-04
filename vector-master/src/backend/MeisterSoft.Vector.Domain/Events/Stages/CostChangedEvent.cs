using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Stages
{
    public sealed class CostChangedEvent : DomainEvent
    {
        public Guid ProjectId { get; }

        public Guid StageId { get; }

        public decimal Cost { get; }

        public CostChangedEvent(Guid projectId, Guid stageId, decimal cost)
        {
            StageId = stageId;
            ProjectId = projectId;
            Cost = cost;
        }
    }
}
