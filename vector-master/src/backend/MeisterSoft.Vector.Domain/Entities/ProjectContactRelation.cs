using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class ProjectContactRelation : Entity, IEntityRelation
    {
        public Guid ProjectId { get; private set; }
        public Project Project { get; private set; }

        public Guid ContactId { get; private set; }
        public Contact Contact { get; private set; }

        private ProjectContactRelation()
        {

        }

        public ProjectContactRelation(Guid projectId, Guid contactId)
        {
            ProjectId = projectId;
            ContactId = contactId;
        }

        public ProjectContactRelation(Project project, Contact contact) : this(project.Id, contact.Id)
        {
            Project = project;
            Contact = contact;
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
