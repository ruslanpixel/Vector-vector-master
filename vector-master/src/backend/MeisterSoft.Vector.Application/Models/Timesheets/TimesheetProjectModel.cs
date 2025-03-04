using MeisterSoft.Vector.Application.Models.Timesheets;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Application.Models
{
    public class TimesheetProjectModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; }

        public IEnumerable<TimesheetStageModel> Stages { get; set; }

        public IEnumerable<TimesheetStageMarkModel> StageMarks { get; set; }
    }
}
