using MeisterSoft.Vector.Autotests.Tools.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.Tools.Attributes
{
    public class ObservableTestMethodAttribute : TestMethodAttribute
    {
        public override TestResult[] Execute(ITestMethod testMethod)
        {
            LogManager.Instance.LogTestStart(testMethod.TestMethodName);

            TestResult[] results = base.Execute(testMethod);

            TestResult[] failedResults = results.Where(r => r.TestFailureException != null).ToArray();

            if (failedResults.Any())
            {
                foreach (TestResult result in failedResults)
                {
                    Exception failureCause = result.TestFailureException;
                    string fullLog = GetErrorMessageForLogging(failureCause.Message,
                        failureCause.StackTrace,
                        failureCause.InnerException.StackTrace);
                    LogManager.Instance.LogTestException(testMethod.TestMethodName, fullLog);
                }
            }
            return results;
        }

        private string GetErrorMessageForLogging(string errorMessage, string exceptionStackTrace, string InnerExceptionStackTrace)
        {
            string mesage = "Exception message:\r\n" + errorMessage +
                "\r\nException Stack Trace:\r\n" + exceptionStackTrace +
                "\r\nInner exception stack trace:\r\n" + InnerExceptionStackTrace;
            return mesage;
        }
    }
}
