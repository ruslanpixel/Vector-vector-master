using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Domain.Entities
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum IterationActiveStatus
    {
        Actived,
        Finished
    }
}
