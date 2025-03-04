using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.WorkingGroupByMarks.Models
{
    [Obfuscation(Exclude = true)]
    public class WorkingGroupByMarksModel
    {
        public Guid MarkId { get; set; }

        public Guid StageMarkId { get; set; }

        public string MarkName { get; set; }

        public string MarkFullName { get; set; }

        public DateRangeModel DateRange { get; set; }

        public DateRangeModel LargestChildrenPeriod { get; set; }

        public WorkingGroupByMarksTeamModel[] Teams { get; set; }

        public WorkingGroupByMarksTaskModel[] Tasks { get; set; }

        public string StageMarkDescription { get; set; }

        public StageMarkStatus StageMarkStatus { get; set; }
    }
}
