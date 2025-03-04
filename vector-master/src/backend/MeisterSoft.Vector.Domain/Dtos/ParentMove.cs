using System;

namespace MeisterSoft.Vector.Domain.Dtos
{
    public abstract class ParentMove
    {
        protected ParentMove(Guid stageId)
        {
            StageId = stageId;
        }

        public Guid StageId { get; }
    }
}
