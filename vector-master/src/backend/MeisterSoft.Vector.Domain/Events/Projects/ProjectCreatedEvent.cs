using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Projects
{
    public sealed class ProjectCreatedEvent : DomainEvent
    {
        public Guid ProjectId { get; }

        public decimal TotalCostOfContractWithoutVac { get; }

        public ProjectCreatedEvent(Guid projectId, decimal totalCostOfContractWithoutVac)
        {
            ProjectId = projectId;
            TotalCostOfContractWithoutVac = totalCostOfContractWithoutVac;
        }
    }
}
