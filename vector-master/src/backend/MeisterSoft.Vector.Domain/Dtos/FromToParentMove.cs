using System;

namespace MeisterSoft.Vector.Domain.Dtos
{
    public sealed class FromToParentMove : ParentMove
    {
        public Guid NewParentStageId { get; }

        public Guid OldParentStageId { get; }

        public FromToParentMove(Guid stageId, Guid newParentStageId, Guid oldParentStageId) : base(stageId)
        {
            NewParentStageId = newParentStageId;
            OldParentStageId = oldParentStageId;
        }
    }
}
