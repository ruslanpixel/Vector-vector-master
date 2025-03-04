using System;

namespace TestIt.WebApi.Exceptions
{
    [Serializable]
    public class LicenseCheckFailedException : Exception
    {
        public LicenseCheckFailedException(string message) : base(message)
        {
        }

        public LicenseCheckFailedException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
