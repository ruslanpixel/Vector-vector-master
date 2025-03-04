using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningReportFilterModel
    {
        public Guid[] ProjectIds { get; set; }
        public Guid[] StageIds { get; set; }
        public Guid[] StageMarkIds { get; set; }
        public Guid[] TaskIds { get; set; }
        public Guid[] TaskStatusIds { get; set; }
        public Guid[] UserIds { get; set; }
        public Guid[] TeamIds { get; set; }
    }
}
