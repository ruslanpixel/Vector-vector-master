using MeisterSoft.Vector.Charting;
using System;
using Newtonsoft.Json;

namespace MeisterSoft.Vector.Application.Models.TotalLaborAccounting
{
    public class TotalLaborAccountingChartItemModel : IChartItemModel
    {
        public DateTime LeftDate { get; set; }

        [JsonIgnore]
        public DateTime RightDate { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalActualMinutes { get; set; }
    }
}
