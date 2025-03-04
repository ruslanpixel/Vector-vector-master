using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningLegendProjectModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; }

        public DateRangeModel Duration { get; set; }

        public PlanningLegendStageModel[] Stages { get; set; }

        public string ProjectContractNumber { get; set; }

        public string ProjectCode { get; set; }
    }
}
