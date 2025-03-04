using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class ProjectSubcontractorRelation : Entity, IEntityRelation
    {
        public Guid ProjectId { get; private set; }
        public Project Project { get; private set; }

        public Guid CounterpartyId { get; private set; }
        public Counterparty Counterparty { get; private set; }

        private ProjectSubcontractorRelation()
        {

        }

        public ProjectSubcontractorRelation(Guid projectId, Guid counterpartyId)
        {
            ProjectId = projectId;
            CounterpartyId = counterpartyId;
        }

        public ProjectSubcontractorRelation(Project project, Counterparty counterparty) : this(project.Id, counterparty.Id)
        {
            Project = project;
            Counterparty = counterparty;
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
