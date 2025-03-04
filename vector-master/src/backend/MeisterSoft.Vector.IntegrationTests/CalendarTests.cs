using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MeisterSoft.Vector.Application.Models;
using Xunit;
using MeisterSoft.Common.Extensions;
using Xunit.Abstractions;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class CalendarTests : BaseTests
    {
        public CalendarTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void SetScheme_ValidScheme_SchemeSet()
        {
            await api.Calendar.SetScheme(data.Calendar.Scheme1);
            await api.Calendar.SetScheme(data.Calendar.Scheme2);

            var response = await api.Calendar.GetScheme();

            CalendarSchemeModel scheme = response.Value;

            Assert.Equal(data.Calendar.Scheme2.Days.Select(d => d.IsWeekend), scheme.Days.Select(d => d.IsWeekend));
            Assert.Equal(data.Calendar.Scheme2.WorkingHours, scheme.WorkingHours);
        }

        [Fact]
        public async void GetScheme_AfterSetScheme_SchemeSet()
        {
            await api.Calendar.SetScheme(data.Calendar.Scheme1);
            await api.Calendar.SetScheme(data.Calendar.Scheme2);

            var response = await api.Calendar.GetScheme();
            CalendarSchemeModel scheme = response.Value;

            Assert.Equal(data.Calendar.Scheme2.WorkingHours, scheme.WorkingHours);
        }

        [Fact]
        public async void GetSpecialDates_AfterAddedExSpecialDates()
        {
            await api.Calendar.SetScheme(data.Calendar.Scheme1);

            CalendarDayModel exCalendarDayModel1 = new CalendarDayModel
            {
                Date = new DateTime(2019, 1, 5).ToUniversalTime(),
                Description = "Descriptio 1n",
                IsHoliday = true,
                IsWeekend = false
            };

            CalendarDayModel exCalendarDayModel2 = new CalendarDayModel
            {
                Date = new DateTime(2019, 1, 7).ToUniversalTime(),
                Description = "Description 2",
                IsHoliday = false,
                IsWeekend = false
            };

            CalendarDayModel exCalendarDayModel3 = new CalendarDayModel
            {
                Date = new DateTime(2019, 1, 8).ToUniversalTime(),
                Description = "Description 3",
                IsHoliday = false,
                IsWeekend = true
            };

            await api.Calendar.AddExCalendarDay(exCalendarDayModel1);
            await api.Calendar.AddExCalendarDay(exCalendarDayModel2);
            await api.Calendar.AddExCalendarDay(exCalendarDayModel3);

            var response = await api.Calendar.GetExSpecialDays();
            IEnumerable<CalendarDayModel> days = response.Value;

            Assert.Equal(3, days.Count());

            CalendarDayModel createdDay1 = days.FirstOrDefault(d => d.Date.DateEquals(exCalendarDayModel1.Date));
            CalendarDayModel createdDay2 = days.FirstOrDefault(d => d.Date.DateEquals(exCalendarDayModel2.Date));
            CalendarDayModel createdDay3 = days.FirstOrDefault(d => d.Date.DateEquals(exCalendarDayModel3.Date));

            Assert.Equal(exCalendarDayModel1.Date.Date, createdDay1.Date.Date);
            Assert.Equal(exCalendarDayModel1.Description, createdDay1.Description);
            Assert.Equal(exCalendarDayModel1.IsHoliday, createdDay1.IsHoliday);
            Assert.Equal(exCalendarDayModel1.IsWeekend, createdDay1.IsWeekend);

            Assert.Equal(exCalendarDayModel2.Date.Date, createdDay2.Date.Date);
            Assert.Equal(exCalendarDayModel2.Description, createdDay2.Description);
            Assert.Equal(exCalendarDayModel2.IsHoliday, createdDay2.IsHoliday);
            Assert.Equal(exCalendarDayModel2.IsWeekend, createdDay2.IsWeekend);

            Assert.Equal(exCalendarDayModel3.Date.Date, createdDay3.Date.Date);
            Assert.Equal(exCalendarDayModel3.Description, createdDay3.Description);
            Assert.Equal(exCalendarDayModel3.IsHoliday, createdDay3.IsHoliday);
            Assert.Equal(exCalendarDayModel3.IsWeekend, createdDay3.IsWeekend);
        }
    }
}
