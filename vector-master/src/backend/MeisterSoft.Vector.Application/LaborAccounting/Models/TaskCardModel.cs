using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace MeisterSoft.Vector.Application.LaborAccounting.Models
{
    public class TaskCardModel : IWithPeriod
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateRangeModel Duration { get; set; }

        public Guid CreatedById { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid WhoAssignedId { get; set; }

        public DateTime AssignedDate { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus Status { get; set; }

        public Guid UserTaskId { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalActualMinutes { get; set; }

        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; }

        public string ProjectShortName { get; set; }

        public Guid StageMarkId { get; set; }

        public Guid MarkId { get; set; }

        [JsonIgnore]
        public DateTime StartDate { get; set; }

        [JsonIgnore]
        public DateTime EndDate { get; set; }

        public bool IsDetached { get; set; }

        public int DatesInDeclinedStatusCount { get; set; }

        public Guid StageId { get; set; }

        public string StageNumber { get; set; }
    }
}
