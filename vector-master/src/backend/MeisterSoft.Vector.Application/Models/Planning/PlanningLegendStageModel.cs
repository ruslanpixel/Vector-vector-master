using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningLegendStageModel
    {
        public Guid StageId { get; set; }

        public string StageName { get; set; }

        public DateRangeModel Duration { get; set; }

        public PlanningLegendStageMarkModel[] StageMarks { get; set; }
    }
}
