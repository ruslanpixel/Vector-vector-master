using System;

namespace MeisterSoft.Vector.Application.Queries.Planning.Dtos
{
    public class PlannedActualUserTaskDto
    {
        public bool IsService { get; set; }

        public Guid UserId { get; set; }

        public Guid TaskId { get; set; }

        public DateTime Date { get; set; }

        public int PlannedMinutes { get; set; }

        public int ActualMinutes { get; set; }

        public string ServiceTaskShortName { get; set; }
        
        public Guid UserTaskId { get;  set; }
    }
}
