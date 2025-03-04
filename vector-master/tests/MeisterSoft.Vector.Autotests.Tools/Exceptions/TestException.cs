using OpenQA.Selenium;
using System;
using System.Diagnostics;

namespace MeisterSoft.Vector.Autotests.Tools.Exceptions
{
    public class TestException : Exception
    {
        private readonly string message;
        public TestException(IWebDriver driver, Exception baseException) : base()
        {

            StackTrace fullTrace = new StackTrace(this);
            StackTrace baseTrack = new StackTrace(baseException);
            message = $"Exception {baseException.Message} was caught on " +
                $"\n{driver.Url}.\n\n" +
                $"Exception Info: {baseException.ToString()}";
            string trace = StackTrace;

        }

        public override string Message => message;
    }
}
