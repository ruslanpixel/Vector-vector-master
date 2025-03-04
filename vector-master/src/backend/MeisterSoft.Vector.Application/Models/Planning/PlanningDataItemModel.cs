using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningDataItemModel
    {
        public Guid UserTaskId { get; set; }

        public PlanningDataItemDateModel[] Dates { get; set; }
    }
}
