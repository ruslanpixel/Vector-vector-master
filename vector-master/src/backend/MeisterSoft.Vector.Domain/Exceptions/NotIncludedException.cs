using System;

namespace MeisterSoft.Vector.Domain.Exceptions
{
    public class NotIncludedException : Exception
    {
        public NotIncludedException()
        {

        }

        public NotIncludedException(string message) : base(message)
        {

        }
    }
}
