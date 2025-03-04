using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlanningValidFilterValuesProjectModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ShortName { get; set; }

        public string Code { get; set; }

        public IdValueModel[] Stages { get; set; }
    }
}
