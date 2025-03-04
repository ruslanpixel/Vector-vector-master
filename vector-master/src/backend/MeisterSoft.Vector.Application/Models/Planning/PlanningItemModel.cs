using MeisterSoft.Vector.Domain.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    [Obfuscation(Exclude = true)]
    public class PlanningItemModel
    {
        public Guid Id { get; set; }

        public Guid? MarkId { get; set; }

        public string[] Path { get; set; }

        public DateRangeModel DateRange { get; set; }

        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; }

        [JsonIgnore]
        internal DateTime StartDate { get; set; }

        [JsonIgnore]
        internal DateTime EndDate { get; set; }
    }
}
