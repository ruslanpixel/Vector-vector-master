using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Stages
{
    public sealed class NormalStageDeletedEvent : DomainEvent
    {
        public Guid StageId { get; }

        public Guid ProjectId { get; }

        public NormalStageDeletedEvent(Guid projectId, Guid stageId)
        {
            ProjectId = projectId;
            StageId = stageId;
        }
    }
}
