using MeisterSoft.Vector.Domain.Events.Base;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.Infrastructure
{
    public interface IDomainEventContainer
    {
        IReadOnlyCollection<DomainEvent> Events { get; }
    }
}
