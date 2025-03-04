using MeisterSoft.Vector.Charting;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    [Obfuscation(Exclude = true)]
    public class HoursWithDate : IWithDate
    {
        public DateTime Date { get; set; }
        public int TotalPlannedMinutes { get; set; }
        public int TotalActualMinutes { get; set; }
    }
}
