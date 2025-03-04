using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Application.LaborAccounting.Dtos
{
    public class TaskDto : IWithPeriod
    {
        public Guid TaskId { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; }
        public Guid? StageId { get; set; }
        public Guid? StageMarkId { get; set; }
        public UserTaskStatus Status { get; set; }
        public bool IsMarkTask { get; set; }
        public Guid UserTaskId { get; set; }
    }
}
