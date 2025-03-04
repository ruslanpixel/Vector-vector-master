using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningValidFilterValuesModel
    {
        public PlanningValidFilterValuesProjectModel[] Projects { get; set; }
        
        public Guid[] MarkIds { get; set; }
        
        public Guid[] UserIds { get; set; }
    }
}
