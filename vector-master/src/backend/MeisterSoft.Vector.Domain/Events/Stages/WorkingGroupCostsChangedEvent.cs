using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Stages
{
    public sealed class WorkingGroupCostsChangedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public decimal WorkingGroupCosts { get; }

        public WorkingGroupCostsChangedEvent(Guid projectId, Guid stageId, decimal workingGroupCosts)
        {
            ProjectId = projectId;
            StageId = stageId;
            WorkingGroupCosts = workingGroupCosts;
        }
    }
}
