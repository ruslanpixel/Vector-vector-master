using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public class WorkingTimeService_GetWorkingMinutesTests
    {
        private readonly CalendarSchemeModel scheme;
        private readonly List<CalendarDay> days;

        private static readonly DateTime testedDay = DateTime.Now.Date;

        private readonly Mock<ICalendarSchemeSettingsService> calendarSchemeSettingsServiceMock;
        private readonly Mock<IGetQueryableQuery> getQueryableQueryMock;

        private readonly WorkingTimeService workingTimeService;

        public WorkingTimeService_GetWorkingMinutesTests()
        {
            scheme = new CalendarSchemeModel()
            {
                WorkingHours = 8,
                Days = new[]
                {
                    new CalendarSchemeDayModel
                    {
                        Key = 0,
                        IsWeekend = true
                    },
                    new CalendarSchemeDayModel
                    {
                        Key = 1,
                        IsWeekend = false
                    },
                    new CalendarSchemeDayModel
                    {
                        Key = 2,
                        IsWeekend = false
                    },
                    new CalendarSchemeDayModel
                    {
                        Key = 3,
                        IsWeekend = false
                    },
                    new CalendarSchemeDayModel
                    {
                        Key = 4,
                        IsWeekend = false
                    },
                    new CalendarSchemeDayModel
                    {
                        Key = 5,
                        IsWeekend = false
                    },
                    new CalendarSchemeDayModel
                    {
                        Key = 6,
                        IsWeekend = true
                    },
                }
            };

            days = new List<CalendarDay>();

            calendarSchemeSettingsServiceMock = new Mock<ICalendarSchemeSettingsService>();
            getQueryableQueryMock = new Mock<IGetQueryableQuery>();

            calendarSchemeSettingsServiceMock
                .Setup(service => service.GetCalendarScheme())
                .Returns(() => Task.FromResult(scheme));

            workingTimeService = new WorkingTimeService(
                calendarSchemeSettingsServiceMock.Object,
                getQueryableQueryMock.Object);
        }

        [Fact]
        public async Task SingleDayInPeriod_DaysCountInReusultIsSingle()
        {
            // Arrange

            // Act
            var dates = await GetWorkingMinutesByTestedDay();

            // Assert
            Assert.Single(dates);
        }

        [Fact]
        public async Task ManyDaysInPeriod_DaysCountInReusultEqualToExpected()
        {
            // Arrange
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(5);

            // Act
            var dates = await GetWorkingMinutes(from, to);

            // Assert
            var expectedDaysCount = (to - from).Days + 1;
            Assert.Equal(expectedDaysCount, dates.Count);
        }

        [Fact]
        public async Task DayBySchemeIsWork_TimeFromScheme()
        {
            // Arrange

            GetTestedDay().IsWeekend = false;

            // Act
            var dates = await GetWorkingMinutesByTestedDay();

            // Assert
            Assert.Equal(scheme.WorkingHours * 60, dates[testedDay]);

        }

        [Fact]
        public async Task DayBySchemeIsWorkAndIsCustomWeekend_TimeIsZero()
        {
            // Arrange
            GetTestedDay().IsWeekend = false;
            AddCustomDay(isWeekend: true);

            // Act
            var dates = await GetWorkingMinutesByTestedDay();

            // Assert
            Assert.Equal(0, dates[testedDay]);
        }

        [Fact]
        public async Task DayBySchemeIsWorkAndIsCustomShortDay_TimeIsShort()
        {
            // Arrange
            const int shortDayHours = 4;

            GetTestedDay().IsWeekend = false;
            AddCustomDay(isWeekend: false, shortDayHours: shortDayHours);

            // Act
            var dates = await GetWorkingMinutesByTestedDay();

            // Assert
            Assert.Equal(shortDayHours * 60, dates[testedDay]);
        }

        [Fact]
        public async Task DayBySchemeIsWeekend_TimeIsZero()
        {
            // Arrange
            GetTestedDay().IsWeekend = true;

            // Act
            var dates = await GetWorkingMinutesByTestedDay();

            // Assert
            Assert.Equal(0, dates[testedDay]);
        }

        [Fact]
        public async Task DayBySchemeIsWeekendAndCustomWorking_TimeFromScheme()
        {
            // Arrange
            GetTestedDay().IsWeekend = true;
            AddCustomDay(isWeekend: false);

            // Act
            var dates = await GetWorkingMinutesByTestedDay();

            // Assert
            Assert.Equal(scheme.WorkingHours * 60, dates[testedDay]);
        }

        [Fact]
        public async Task DayBySchemeIsWeekendAndCustomIsShort_TimeIsShort()
        {
            // Arrange
            const int shortDayHours = 4;

            GetTestedDay().IsWeekend = true;
            AddCustomDay(isWeekend: false, shortDayHours: shortDayHours);

            // Act
            var dates = await GetWorkingMinutesByTestedDay();

            // Assert
            Assert.Equal(shortDayHours * 60, dates[testedDay]);
        }

        private void AddCustomDay(bool isWeekend, int? shortDayHours = null)
        {
            days.Add(new CalendarDay
            {
                Day = testedDay,
                IsWeekend = isWeekend,
                ShortDayHours = shortDayHours
            });
        }

        private async Task<Dictionary<DateTime, int>> GetWorkingMinutes(DateTime from, DateTime to)
        {
            getQueryableQueryMock.Setup(query => query.Execute<CalendarDay>())
                .Returns(MoqUtils.GetMockedQueryable(days.ToArray()));

            return await workingTimeService.GetWorkingMinutes(from, to);
        }

        private async Task<Dictionary<DateTime, int>> GetWorkingMinutesByTestedDay()
        {
            DateTime from = testedDay;
            DateTime to = testedDay;

            return await GetWorkingMinutes(from, to);
        }

        private CalendarSchemeDayModel GetTestedDay()
        {
            return scheme.Days.First(day => day.Key == (int)testedDay.DayOfWeek);
        }
    }
}
