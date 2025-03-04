using MeisterSoft.Vector.Charting;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public sealed class ChartPeriodServicePerPeriodsTests
    {
        private readonly ChartPeriodService _chartPeriodService = new ChartPeriodService();

        private readonly Dictionary<TimeChartStep, Dates> _datesDictionary;

        public ChartPeriodServicePerPeriodsTests()
        {
            _datesDictionary = new Dictionary<TimeChartStep, Dates>();

            _datesDictionary.Add(TimeChartStep.PerWeek, new Dates
            {
                DayBeforeStart = DateTimeUitls.ParseExact("8.02.2020"),
                FirstDay = DateTimeUitls.ParseExact("10.02.2020"),
                Day1 = DateTimeUitls.ParseExact("12.02.2020"),
                Day2 = DateTimeUitls.ParseExact("13.02.2020"),
                LastDay = DateTimeUitls.ParseExact("16.02.2020"),
                DayAfterEnd = DateTimeUitls.ParseExact("18.02.2020")
            });

            _datesDictionary.Add(TimeChartStep.PerMonth, new Dates
            {
                DayBeforeStart = DateTimeUitls.ParseExact("8.01.2020"),
                FirstDay = DateTimeUitls.ParseExact("1.02.2020"),
                Day1 = DateTimeUitls.ParseExact("10.02.2020"),
                Day2 = DateTimeUitls.ParseExact("15.02.2020"),
                LastDay = DateTimeUitls.ParseExact("29.02.2020"),
                DayAfterEnd = DateTimeUitls.ParseExact("14.03.2020")
            });

            _datesDictionary.Add(TimeChartStep.PerQuarter, new Dates
            {
                DayBeforeStart = DateTimeUitls.ParseExact("8.02.2020"),
                FirstDay = DateTimeUitls.ParseExact("1.04.2020"),
                Day1 = DateTimeUitls.ParseExact("10.05.2020"),
                Day2 = DateTimeUitls.ParseExact("20.06.2020"),
                LastDay = DateTimeUitls.ParseExact("30.06.2020"),
                DayAfterEnd = DateTimeUitls.ParseExact("18.08.2020")
            });

            _datesDictionary.Add(TimeChartStep.PerYear, new Dates
            {
                DayBeforeStart = DateTimeUitls.ParseExact("8.02.2019"),
                FirstDay = DateTimeUitls.ParseExact("1.01.2020"),
                Day1 = DateTimeUitls.ParseExact("10.05.2020"),
                Day2 = DateTimeUitls.ParseExact("20.06.2020"),
                LastDay = DateTimeUitls.ParseExact("31.12.2020"),
                DayAfterEnd = DateTimeUitls.ParseExact("18.08.2021")
            });
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_BothDaysInOneWeek_SinglePeriod(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].Day1;
            DateTime to = _datesDictionary[timeChartStep].Day2;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Single(periods);
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_BothDaysInOneWeek_ExpectedWeekPeriods(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].Day1;
            DateTime to = _datesDictionary[timeChartStep].Day2;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Equal(from, periods[0].From);
            Assert.Equal(to, periods[0].To);
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_FirstDayBeforeStartOfWeek_TwoPeriods(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].DayBeforeStart;
            DateTime to = _datesDictionary[timeChartStep].Day1;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Equal(2, periods.Length);
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_FirstDayBeforeStartOfWeek_ExpectedWeekPeriods(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].DayBeforeStart;
            DateTime to = _datesDictionary[timeChartStep].Day1;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Equal(from, periods[0].From);
            Assert.Equal(_datesDictionary[timeChartStep].FirstDay.AddDays(-1), periods[0].To);

            Assert.Equal(_datesDictionary[timeChartStep].FirstDay, periods[1].From);
            Assert.Equal(to, periods[1].To);
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_SecondDayAfterStartOfWeek_TwoPeriods(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].Day1;
            DateTime to = _datesDictionary[timeChartStep].DayAfterEnd;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Equal(2, periods.Length);
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_SecondDayAfterStartOfWeek_ExpectedWeekPeriods(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].Day1;
            DateTime to = _datesDictionary[timeChartStep].DayAfterEnd;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Equal(from, periods[0].From);
            Assert.Equal(_datesDictionary[timeChartStep].LastDay, periods[0].To);

            Assert.Equal(_datesDictionary[timeChartStep].LastDay.AddDays(1), periods[1].From);
            Assert.Equal(to, periods[1].To);
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_BothDaysOutOfWeek_ThreePeriods(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].DayBeforeStart;
            DateTime to = _datesDictionary[timeChartStep].DayAfterEnd;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Equal(3, periods.Length);
        }

        [Theory]
        [InlineData(TimeChartStep.PerWeek)]
        [InlineData(TimeChartStep.PerMonth)]
        [InlineData(TimeChartStep.PerQuarter)]
        [InlineData(TimeChartStep.PerYear)]
        public void GetChartPeriodPeriods_BothDaysOutOfWeek_ExpectedWeekPeriods(TimeChartStep timeChartStep)
        {
            // Arrange
            DateTime from = _datesDictionary[timeChartStep].DayBeforeStart;
            DateTime to = _datesDictionary[timeChartStep].DayAfterEnd;

            // Act
            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep).ToArray();

            // Assert
            Assert.Equal(from, periods[0].From);
            Assert.Equal(_datesDictionary[timeChartStep].FirstDay.AddDays(-1), periods[0].To);

            Assert.Equal(_datesDictionary[timeChartStep].FirstDay, periods[1].From);
            Assert.Equal(_datesDictionary[timeChartStep].LastDay, periods[1].To);

            Assert.Equal(_datesDictionary[timeChartStep].LastDay.AddDays(1), periods[2].From);
            Assert.Equal(to, periods[2].To);
        }

        private class Dates
        {
            public DateTime DayBeforeStart { get; set; }
            public DateTime FirstDay { get; set; }
            public DateTime Day1 { get; set; }
            public DateTime Day2 { get; set; }
            public DateTime LastDay { get; set; }
            public DateTime DayAfterEnd { get; set; }
        }
    }
}
