using MeisterSoft.Vector.Domain.Events.Base;
using System;

namespace MeisterSoft.Vector.Domain.Events.Projects
{
    public sealed class ProjectManagerSetEvent : DomainEvent
    {
        public Guid ProjectId { get; }

        public Guid ProjectManagerId { get; }

        public ProjectManagerSetEvent(Guid projectId, Guid projectManagerId)
        {
            ProjectId = projectId;
            ProjectManagerId = projectManagerId;
        }
    }
}
