using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace MeisterSoft.Vector.Application.Models.TotalLaborAccounting
{
    public class TotalLaborAccountingTaskModel
    {
        public Guid TaskId { get; set; }

        public string TaskName { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalAcceptedActualMinutes { get; set; }

        public int TotalNotAcceptedActualMinutes { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus AggregateStatus { get; set; }
    }
}
