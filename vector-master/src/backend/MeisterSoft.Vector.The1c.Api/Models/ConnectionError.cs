using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.The1c.Api.Models
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ConnectionError
    {
        InvalidCredentials,
        ServerError,
        InvalidMetadata,
        MetadataNotFound
    }
}