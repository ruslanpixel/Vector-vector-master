using System;
using MeisterSoft.Vector.Domain.Events.Base;

namespace MeisterSoft.Vector.Domain.Events.Projects
{
    public sealed class TotalCostOfContractWithoutVacChangedEvent : DomainEvent
    {
        public Guid ProjectId { get; }

        public decimal TotalCostOfContractWithoutVac { get; }

        public TotalCostOfContractWithoutVacChangedEvent(Guid projectId, decimal totalCostOfContractWithoutVac)
        {
            ProjectId = projectId;
            TotalCostOfContractWithoutVac = totalCostOfContractWithoutVac;
        }
    }
}
