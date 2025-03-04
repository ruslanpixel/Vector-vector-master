using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Common.Extensions
{
    public static class DateTimeExtensions
    {
        public static string ToIso8601(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
        }

        public static bool DateEquals(this DateTime thisDate, DateTime equalDate)
        {
            return thisDate.Date.Date == equalDate.Date;
        }

        public static bool InRange(this DateTime thisDate, DateTime from, DateTime to)
        {
            return thisDate.Date.Date >= from.Date && thisDate.Date.Date <= to.Date;
        }

        public static IReadOnlyCollection<DateTime> ToRange(this (DateTime from, DateTime to) period)
        {
            List<DateTime> allDates = new List<DateTime>();

            for (DateTime date = period.from; date <= period.to; date = date.AddDays(1))
                allDates.Add(date);

            return allDates;
        }
    }
}
