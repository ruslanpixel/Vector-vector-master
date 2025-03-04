using System;

namespace MeisterSoft.Vector.Domain.Exceptions
{
    public abstract class DomainValidationException : Exception
    {
        public abstract object ToObject();
    }
}
