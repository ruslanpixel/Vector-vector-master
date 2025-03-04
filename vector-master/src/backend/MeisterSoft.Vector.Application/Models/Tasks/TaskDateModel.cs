using MeisterSoft.Vector.Domain.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace MeisterSoft.Vector.Application.Models.Tasks
{
    public class TaskDateModel
    {
        public DateTime Date { get; set; }

        public int PlannedMinutes { get; set; }

        public int ActualMinutes { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public TimesheetStatus Status { get; set; }

        public int CommentsCount { get; set; }
    }
}