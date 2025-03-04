using System;

namespace MeisterSoft.Vector.Application.Queries.Planning.Dtos
{
    public class TaskInfoDto
    {
        public Guid TaskId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string TaskName { get; set; }

        public Guid? StageId { get; set; }
        public string StageName { get; set; }

        public Guid? StageMarkId { get; set; }
        public string StageMarkName { get; set; }

        public Guid ProjectId { get; set; }
        public string ProjectCode { get; set; }
        public string ProjectName { get; set; }
    }
}
