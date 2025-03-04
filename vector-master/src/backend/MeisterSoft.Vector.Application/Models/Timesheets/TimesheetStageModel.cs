using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Application.Models
{
    public class TimesheetStageModel
    {
        public string[] Path { get; set; }

        public Guid StageId { get; set; } //todo: возможно убрать

        public string StageName { get; set; } //todo: возможно убрать

        public Guid ProjectId { get; set; }

        public IEnumerable<TimesheetTaskModel> Tasks { get; set; }
    }
}
