using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum PlanningExcelReportMode
    {
        PlannedTime,
        ActualTime
    }
}
