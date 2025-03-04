using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Charting;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public sealed class TotalLaborAccountingChartItemGrouper
    {
        private readonly IChartGroupService _chartGroupService;

        public TotalLaborAccountingChartItemGrouper(IChartGroupService chartGroupService)
        {
            _chartGroupService = chartGroupService;
        }

        public TotalLaborAccountingChartItemModel[] GroupDates(HoursWithDate[] days,
            DateTime from, DateTime to)
        {
            TimeChartStep timeChartStep = TimeChartStep.PerDay;

            return _chartGroupService.GroupDates<HoursWithDate, TotalLaborAccountingChartItemModel>(
                days, from, to, timeChartStep,
                  fillPeriod: (selectedDays, model) =>
                  {
                      model.TotalPlannedMinutes = selectedDays.Sum(d => d.TotalPlannedMinutes);
                      model.TotalActualMinutes = selectedDays.Sum(d => d.TotalActualMinutes);
                  },
                  enrichLastPeriod: (selectedDay, model) =>
                  {
                      model.TotalPlannedMinutes += selectedDay.TotalPlannedMinutes;
                      model.TotalActualMinutes += selectedDay.TotalActualMinutes;
                  })
                  .ToArray();
        }
    }
}
