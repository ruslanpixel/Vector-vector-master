using MeisterSoft.Common.IntegrationTests;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public sealed class XUnitOutputTestLogger : ITestLogger
    {
        private readonly ITestOutputHelper _testOutputHelper;

        public XUnitOutputTestLogger(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
        }

        public void WriteLine(string message)
        {
            _testOutputHelper.WriteLine(message);
        }
    }
}
