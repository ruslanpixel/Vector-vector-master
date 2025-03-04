using MeisterSoft.Vector.Domain.Events.Base;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Infrastructure
{
    public interface IDomainEventPublisher
    {
        void Publish<TDomainEvent>(TDomainEvent domainEvent) where TDomainEvent : DomainEvent;
        void Publish<TDomainEvent>(IEnumerable<TDomainEvent> domainEvents) where TDomainEvent : DomainEvent;
    }
}
