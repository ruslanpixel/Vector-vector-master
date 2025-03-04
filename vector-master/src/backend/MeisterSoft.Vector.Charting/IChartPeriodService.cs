using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Charting
{
    public interface IChartPeriodService
    {
        IEnumerable<ChartPeriod> GetChartPeriods(DateTime from, DateTime to, TimeChartStep timeChartStep);
    }
}