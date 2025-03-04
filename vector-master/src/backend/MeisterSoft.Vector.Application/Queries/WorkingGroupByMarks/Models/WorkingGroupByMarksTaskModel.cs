using System;
using System.Reflection;
using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.Models.WorkingGroupByMarks.Models
{
    [Obfuscation(Exclude = true)]
    public class WorkingGroupByMarksTaskModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public DateRangeModel DateRange { get; set; }

        public Guid[] UserIds { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus Status { get; set; }
    }
}
