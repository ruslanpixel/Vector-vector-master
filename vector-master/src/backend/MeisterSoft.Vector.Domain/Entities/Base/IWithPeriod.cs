using System;

namespace MeisterSoft.Vector.Domain.Entities.Base
{
    public interface IWithPeriod
    {
        DateTime StartDate { get; }
        DateTime EndDate { get; }
    }
}
