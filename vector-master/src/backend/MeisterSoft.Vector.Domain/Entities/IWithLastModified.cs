using System;

namespace MeisterSoft.Vector.Domain.Entities
{
    public interface IWithLastModified
    {
        DateTimeOffset LastModifiedDate { get; set; }

        Guid LastModifiedById { get; set; }
    }
}