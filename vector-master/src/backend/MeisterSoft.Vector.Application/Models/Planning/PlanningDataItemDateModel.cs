using MeisterSoft.Vector.Domain.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningDataItemDateModel
    {
        public DateTime Date { get; set; }

        public int PlannedMinutes { get; set; }
      
        public int ActualMinutes { get; internal set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public TimesheetStatus Status { get; internal set; }
        
        public int CommentsCount { get; internal set; }
    }
}
