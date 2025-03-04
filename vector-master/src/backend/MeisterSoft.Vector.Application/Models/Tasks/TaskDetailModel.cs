using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace MeisterSoft.Vector.Application.Models.Tasks
{
    public class TaskDetailModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; }

        public Guid TaskId { get; set; }

        public string TaskName { get; set; }

        public string TaskDescription { get; set; }

        public DateRangeModel TaskDuration { get; set; }

        public DateRangeModel StageMarkDuration { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus TaskAggregateStatus { get; set; }

        public Guid StageMarkId { get; set; }

        public string StageMarkName { get; set; }

        public TaskPerformerModel Performer { get; set; }

        public TaskPerformerModel[] DetachedPerformers { get; set; }

        public string[] Path { get; set; }

        public Guid CreatedById { get; set; }

        public Guid UserTaskId { get; set; }

        public string MarkDescription { get; set; }

        /// <summary>
        /// Может ли текущий пользователь системы редактировать карточку задачи
        /// </summary>
        public bool IsEditable { get; set; }

        public bool HasChangedAndDetachedUsers { get; set; }

        public int DatesInNewStatusCount { get; set; }

        [JsonIgnore]
        internal DateTime TaskStartDate { get; set; }

        [JsonIgnore]
        internal DateTime TaskEndDate { get; set; }

        [JsonIgnore]
        internal DateTime StageMarkStartDate { get; set; }

        [JsonIgnore]
        internal DateTime StageMarkEndDate { get; set; }
    }
}
