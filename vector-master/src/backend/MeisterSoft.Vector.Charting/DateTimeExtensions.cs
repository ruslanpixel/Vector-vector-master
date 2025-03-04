using System;

namespace MeisterSoft.Vector.Charting
{
    public static class DateTimeExtensions
    {
        public static DateTime GetLastDayOfWeek(this DateTime date)
        {
            if (date.DayOfWeek == DayOfWeek.Sunday)
                return date;

            int daysToSunday = 7 - (int)date.DayOfWeek;

            return date.AddDays(daysToSunday);
        }

        public static DateTime GetMonday(this DateTime date)
        {
            return date.GetLastDayOfWeek().AddDays(-6);
        }

        public static DateTime GetFirstDayOfMonth(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        public static int GetDaysInMonth(this DateTime date)
        {
            return DateTime.DaysInMonth(date.Year, date.Month);
        }

        public static DateTime GetLastDayOfMonth(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.GetDaysInMonth());
        }

        public static int GetQuarter(this DateTime date)
        {
            return ((date.Month + 2) / 3);
        }

        public static DateTime GetLastDayQuarter(this DateTime date)
        {
            var quarter = date.GetQuarter();

            switch (quarter)
            {
                case 1: return new DateTime(date.Year, 3, 1).GetLastDayOfMonth();
                case 2: return new DateTime(date.Year, 6, 1).GetLastDayOfMonth();
                case 3: return new DateTime(date.Year, 9, 1).GetLastDayOfMonth();
                case 4: return new DateTime(date.Year, 12, 1).GetLastDayOfMonth();
            }

            throw new ArgumentException();
        }

        public static DateTime GetLastDayYear(this DateTime date)
        {
            return new DateTime(date.Year, 12, 31);
        }
    }
}
