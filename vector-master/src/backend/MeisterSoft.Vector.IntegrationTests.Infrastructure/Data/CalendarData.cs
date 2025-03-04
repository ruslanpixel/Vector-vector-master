using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Data
{
    public class CalendarData : BaseData
    {
        public CalendarSchemeModel Scheme1 = new CalendarSchemeModel
        {
            Days = new List<CalendarSchemeDayModel>
            {
                new CalendarSchemeDayModel{ Key = 0, IsWeekend = true },
                new CalendarSchemeDayModel{ Key = 1, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 2, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 3, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 4, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 5, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 6, IsWeekend = true }
            },

            WorkingHours = 4
        };

        public readonly CalendarSchemeModel Scheme2 = new CalendarSchemeModel
        {
            Days = new List<CalendarSchemeDayModel>
            {
                new CalendarSchemeDayModel{ Key = 0, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 1, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 2, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 3, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 4, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 5, IsWeekend = true },
                new CalendarSchemeDayModel{ Key = 6, IsWeekend = true }
            },

            WorkingHours = 4

        };

        public CalendarSchemeModel Scheme3 = new CalendarSchemeModel
        {
            Days = new List<CalendarSchemeDayModel>
            {
                new CalendarSchemeDayModel{ Key = 0, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 1, IsWeekend = true },
                new CalendarSchemeDayModel{ Key = 2, IsWeekend = true },
                new CalendarSchemeDayModel{ Key = 3, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 4, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 5, IsWeekend = false },
                new CalendarSchemeDayModel{ Key = 6, IsWeekend = false }
            },

            WorkingHours = 4
        };


        public readonly DateTime From = new DateTime(2018, 12, 3);

        public readonly DateTime To = new DateTime(2018, 12, 9);

        public readonly int DaysRange = 7;

        public readonly DateTime HolidayInWorkingDay = new DateTime(2018, 12, 6);

        public readonly DateTime HolidayInHoliday = new DateTime(2018, 12, 8);

        public readonly DateTime WorkingDayInWorkingDay = new DateTime(2018, 12, 6);

        public readonly DateTime WorkingDayInHoliday = new DateTime(2018, 12, 8);

        public readonly string Descr1 = "Comment1";

        public readonly string Descr2 = "Comment2";
    }
}
