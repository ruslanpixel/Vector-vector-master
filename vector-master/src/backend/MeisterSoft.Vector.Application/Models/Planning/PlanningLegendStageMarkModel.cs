using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.StageMarks;
using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningLegendStageMarkModel
    {
        public Guid StageMarkId { get; set; }

        public string StageMarkName { get; set; }

        public string StageMarkFullName { get; set; }

        public DateRangeModel Duration { get; set; }

        public Guid MarkId { get; set; }

        public PlanningLegendTeamModel[] Teams { get; set; }

        public PlanningLegendUserTaskModel[] UserTasks { get; set; }

        public StageMarkStatus StageMarkStatus { get; set; }
    }
}
