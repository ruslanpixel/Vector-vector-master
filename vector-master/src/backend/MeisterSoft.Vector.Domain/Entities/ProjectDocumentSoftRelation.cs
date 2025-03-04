using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class ProjectDocumentSoftRelation : Entity, IEntityRelation
    {
        public Guid ProjectId { get; private set; }
        public Project Project { get; private set; }

        public Guid DocumentId { get; private set; }
        public Document Document { get; private set; }

        private ProjectDocumentSoftRelation()
        {

        }

        public ProjectDocumentSoftRelation(Project project, Guid documentId)
        {
            ProjectId = project.Id;
            Project = project;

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
