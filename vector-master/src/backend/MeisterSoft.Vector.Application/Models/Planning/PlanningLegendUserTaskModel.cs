using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningLegendUserTaskModel
    {
        public Guid TaskId { get; set; }

        public string TaskName { get; set; }

        public DateRangeModel Duration { get; set; }

        public Guid? UserId { get; set; }

        public Guid? TeamId { get; set; }

        public Guid? UserTaskId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus UserTaskStatus { get; set; }

        public bool HasChangedAndDetachedUsers { get; set; }

        public int DatesInNewStatusCount { get; set; }
    }
}
