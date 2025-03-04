using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Charting
{
    internal sealed class ChartPeriodService : IChartPeriodService
    {
        public IEnumerable<ChartPeriod> GetChartPeriods(DateTime from, DateTime to, TimeChartStep timeChartStep)
        {
            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            if (Enum.IsDefined(typeof(TimeChartStep), timeChartStep) == false)
                throw new ArgumentException(nameof(timeChartStep));

            Func<DateTime, DateTime> getLastDayInPeriod = null;

            switch (timeChartStep)
            {
                case TimeChartStep.PerDay: getLastDayInPeriod = dateTime => dateTime; break;
                case TimeChartStep.PerWeek: getLastDayInPeriod = dateTime => dateTime.GetLastDayOfWeek(); break;
                case TimeChartStep.PerMonth: getLastDayInPeriod = dateTime => dateTime.GetLastDayOfMonth(); break;
                case TimeChartStep.PerQuarter: getLastDayInPeriod = dateTime => dateTime.GetLastDayQuarter(); break;
                case TimeChartStep.PerYear: getLastDayInPeriod = dateTime => dateTime.GetLastDayYear(); break;
            }

            return GetChartPeriods(from, to, getLastDayInPeriod);
        }

        private IEnumerable<ChartPeriod> GetChartPeriods(DateTime from, DateTime to,
            Func<DateTime, DateTime> getLastDayInPeriod)
        {
            if (getLastDayInPeriod == null)
                throw new ArgumentNullException(nameof(getLastDayInPeriod));

            var periods = new List<ChartPeriod>();

            periods.Add(new ChartPeriod
            {
                From = from,
                To = getLastDayInPeriod(from)
            });

            from = getLastDayInPeriod(from).AddDays(1);

            var toLastDayInLastPeriod = getLastDayInPeriod(to);

            while (from <= toLastDayInLastPeriod)
            {
                periods.Add(new ChartPeriod
                {
                    From = from,
                    To = getLastDayInPeriod(from)
                });

                from = getLastDayInPeriod(from).AddDays(1);
            }

            periods.Last().To = to;

            return periods;
        }
    }
}
