using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum StageMarkStatus
    {
        New,
        InProgress,
        Done
    }
}
