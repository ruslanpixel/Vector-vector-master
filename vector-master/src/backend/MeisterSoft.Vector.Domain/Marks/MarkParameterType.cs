using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Domain.Marks
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum MarkParameterType
    {
        Number,
        Dictionary
    }
}
