using System;
using System.Runtime.Serialization;

namespace TestIt.WebApi.Exceptions
{
    public class LicenseUsersAmountExceededException : Exception
    {
        public LicenseUsersAmountExceededException()
        {
        }

        public LicenseUsersAmountExceededException(string message) : base(message)
        {
        }

        public LicenseUsersAmountExceededException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected LicenseUsersAmountExceededException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
