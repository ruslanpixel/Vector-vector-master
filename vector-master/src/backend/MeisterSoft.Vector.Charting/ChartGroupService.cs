using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Charting
{
    internal sealed class ChartGroupService : IChartGroupService
    {
        private readonly IChartPeriodService _chartPeriodService;

        public ChartGroupService(IChartPeriodService chartPeriodService)
        {
            _chartPeriodService = chartPeriodService;
        }

        public IEnumerable<TChartItemModel> GroupDates<TWithDate, TChartItemModel>(IEnumerable<TWithDate> days,
            DateTime from, DateTime to, TimeChartStep timeChartStep,
            Action<IEnumerable<TWithDate>, TChartItemModel> fillPeriod,
            Action<TWithDate, TChartItemModel> enrichLastPeriod)
                where TWithDate : IWithDate
                where TChartItemModel : IChartItemModel, new()
        {
            var result = new List<TChartItemModel>();

            var periods = _chartPeriodService.GetChartPeriods(from, to, timeChartStep);

            foreach (var period in periods)
            {
                TWithDate[] selectedDays = GetSelectedDays(period);

                var item = new TChartItemModel
                {
                    LeftDate = period.From,
                    RightDate = period.To
                };

                fillPeriod(selectedDays, item);

                result.Add(item);
            }

            EnrichInLastPeriodLastDate();

            return result.ToArray();

            TWithDate[] GetSelectedDays(ChartPeriod chartPeriod)
            {
                if (timeChartStep == TimeChartStep.PerDay)
                {
                    return days
                        .Where(d => d.Date == chartPeriod.From) // так как Trom == To
                        .ToArray();
                }
                else
                {
                    return days
                      .Where(d => d.Date >= chartPeriod.From && d.Date < chartPeriod.To)
                      .ToArray();
                }
            }

            void EnrichInLastPeriodLastDate()
            {
                if (timeChartStep == TimeChartStep.PerDay)
                    return;

                var lastPeriod = periods.Last();

                var lastResult = result.FirstOrDefault(r => r.LeftDate == lastPeriod.From);

                if (lastResult == null)
                {
                    lastResult = new TChartItemModel
                    {
                        LeftDate = lastPeriod.From,
                        RightDate = lastPeriod.To
                    };
                }

                var dayByLastPeriod = days
                    .FirstOrDefault(d => d.Date == lastPeriod.To);

                if (dayByLastPeriod != null)
                    enrichLastPeriod(dayByLastPeriod, lastResult);
            }
        }
    }
}
