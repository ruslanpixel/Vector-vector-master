using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class ReportsTests : BaseTests
    {
        public ReportsTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task GetActualHoursReport()
        {
            // Arrange
            var date = DateTime.Now;

            var from = date;
            var to = date;

            // Act
            var response = await api.Reports.GetActualHoursReport(from, to);

            // Assert
            ResponseAssert.Ok(response);
        }
    }
}
