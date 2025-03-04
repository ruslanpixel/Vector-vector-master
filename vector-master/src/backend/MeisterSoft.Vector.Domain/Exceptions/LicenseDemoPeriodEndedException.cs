using System;

namespace TestIt.WebApi.Exceptions
{
    [Serializable]
    public class LicenseDemoPeriodEndedException : Exception
    {
        public LicenseDemoPeriodEndedException(string message) : base(message)
        {
        }

        public LicenseDemoPeriodEndedException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
