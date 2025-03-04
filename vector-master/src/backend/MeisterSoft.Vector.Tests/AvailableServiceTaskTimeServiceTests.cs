using MeisterSoft.Vector.Domain.Services;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public class AvailableServiceTaskTimeServiceTests
    {
        private const int minutesInHour = 60;

        private readonly AvailableServiceTaskTimeService availableServiceTaskTimeService;

        public AvailableServiceTaskTimeServiceTests()
        {
            availableServiceTaskTimeService = new AvailableServiceTaskTimeService();
        }

        [Theory]
        [InlineData(8, 0, 0, 8)]
        [InlineData(12, 0, 0, 12)]
        [InlineData(15, 0, 0, 12)]
        [InlineData(8, 12, 0, 0)]
        [InlineData(8, 8, 4, 0)]
        [InlineData(8, 8, 0, 4)]
        [InlineData(8, 4, 4, 4)]
        [InlineData(8, 0, 4, 4)]
        public void GetAvailableServiceTaskTime(
             int schemeTime,
             int totalTimeByMarkTasks,
             int totalTimeByServiceTasks,
             int expectedAvailableTime)
        {
            // Arrange

            // Act
            var actualAvailableTime = availableServiceTaskTimeService.GetAvailableServiceTaskTime(
                schemeTime * minutesInHour,
                totalTimeByMarkTasks * minutesInHour,
                totalTimeByServiceTasks * minutesInHour);

            // Assert
            Assert.Equal(expectedAvailableTime * minutesInHour, actualAvailableTime);
        }
    }
}
