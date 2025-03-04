using System;

namespace MeisterSoft.Vector.Domain.Dtos
{
    public sealed class ToRootParentMove : ParentMove
    {
        public Guid OldParentStageId { get; }

        public ToRootParentMove(Guid stageId, Guid oldParentStageId) : base(stageId)
        {
            OldParentStageId = oldParentStageId;
        }
    }
}
