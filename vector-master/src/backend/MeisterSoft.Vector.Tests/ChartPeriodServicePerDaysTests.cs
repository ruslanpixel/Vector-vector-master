using MeisterSoft.Vector.Charting;
using System;
using System.Linq;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public sealed class ChartPeriodServicePerDaysTests
    {
        private readonly ChartPeriodService _chartPeriodService = new ChartPeriodService();

        private static readonly TimeChartStep _timeChartStep = TimeChartStep.PerDay;

        [Fact]
        public void GetChartPeriodPeriods_OneDay_SinglePeriod()
        {
            // Arrange
            DateTime from = DateTimeUitls.ParseExact("10.12.2018");
            DateTime to = DateTimeUitls.ParseExact("10.12.2018");

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, _timeChartStep).ToArray();

            // Assert
            Assert.Single(periods);

            var period = periods.First();

            Assert.Equal(from, period.From);
            Assert.Equal(to, period.To);
        }

        [Fact]
        public void GetChartPeriodPeriods_TwoDays_TwoPeriods()
        {
            // Arrange
            DateTime from = DateTimeUitls.ParseExact("10.02.2020");
            DateTime to = DateTimeUitls.ParseExact("11.02.2020");

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, _timeChartStep).ToArray();

            // Assert
            Assert.Equal(2, periods.Length);

            Assert.Equal(from, periods[0].From);
            Assert.Equal(from, periods[0].To);

            Assert.Equal(to, periods[1].From);
            Assert.Equal(to, periods[1].To);
        }
    }
}
