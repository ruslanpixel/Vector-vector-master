using System;
using System.Runtime.Serialization;

namespace TestIt.WebApi.Exceptions
{
    public class LicenseAttemptToAddExceededAmoutOfUsersException : Exception
    {
        public LicenseAttemptToAddExceededAmoutOfUsersException()
        {
        }

        public LicenseAttemptToAddExceededAmoutOfUsersException(string message) : base(message)
        {
        }

        public LicenseAttemptToAddExceededAmoutOfUsersException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected LicenseAttemptToAddExceededAmoutOfUsersException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
