using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.Models.Timesheets
{
    public class TimesheetStageMarkModel
    {
        public string[] Path { get; set; }

        public Guid StageMarkId { get; set; }

        public string StageMarkName { get; set; }

        public Guid ProjectId { get; set; }

        public IEnumerable<TimesheetTaskModel> Tasks { get; set; }
    }
}
