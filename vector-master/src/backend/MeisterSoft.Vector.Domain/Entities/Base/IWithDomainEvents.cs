using MeisterSoft.Vector.Domain.Events.Base;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Entities.Base
{
    public interface IWithDomainEvents
    {
        IEnumerable<DomainEvent> DomainEvents { get; }
        void Clear();
    }
}
