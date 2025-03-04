using System;

namespace MeisterSoft.Vector.Application.Queries.WorkingGroupByMarks.Models
{
    public class WorkingGroupFilterModel
    {
        public Guid[] StageMarkIds { get; set; }

        public Guid[] TeamIds { get; set; }
    }
}
