using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.Models
{
    public class TimesheetTaskModel
    {
        public TaskModel Task { get; set; }
        
        public Guid StageId { get; set; }
        public string StageName { get; set; }
        
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; }

        public Guid StageMarkId { get; set; }
        public string StageMarkName { get; set; }

        public IEnumerable<EmployeeDateModel> Days { get; set; }
    }
}
