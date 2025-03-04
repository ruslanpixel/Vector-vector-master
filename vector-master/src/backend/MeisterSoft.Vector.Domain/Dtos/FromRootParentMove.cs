using System;

namespace MeisterSoft.Vector.Domain.Dtos
{
    public sealed class FromRootParentMove : ParentMove
    {
        public Guid NewParentStageId { get; }

        public FromRootParentMove(Guid stageId, Guid newParentStageId) : base(stageId)
        {
            NewParentStageId = newParentStageId;
        }
    }
}
