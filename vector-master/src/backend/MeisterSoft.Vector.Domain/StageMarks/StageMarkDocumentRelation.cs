using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkDocumentRelation : Entity, IEntityRelation
    {
        public Guid DocumentId { get; set; }
        public Document Document { get; set; }

        public Guid StageMarkId { get; set; }
        public StageMark StageMark { get; set; }

        private StageMarkDocumentRelation()
        {

        }

        public StageMarkDocumentRelation(Guid stageMarkId, Guid documentId)
        {
            StageMarkId = stageMarkId;
            DocumentId = documentId;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

        public void Recovery()
        {
            IsDeleted = false;
        }
    }
}
