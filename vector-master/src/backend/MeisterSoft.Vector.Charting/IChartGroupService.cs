using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Charting
{
    public interface IChartGroupService
    {
        IEnumerable<TChartItemModel> GroupDates<TWithDate, TChartItemModel>(IEnumerable<TWithDate> days, DateTime from, DateTime to, 
            TimeChartStep timeChartStep, Action<IEnumerable<TWithDate>, TChartItemModel> fillPeriod,
            Action<TWithDate, TChartItemModel> enrichLastPeriod)
            where TWithDate : IWithDate
            where TChartItemModel : IChartItemModel, new();
    }
}