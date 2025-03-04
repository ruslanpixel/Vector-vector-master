using System;

namespace MeisterSoft.Vector.Charting
{
    public interface IChartItemModel
    {
        DateTime LeftDate { get; set; }

        DateTime RightDate { get; set; }
    }
}
