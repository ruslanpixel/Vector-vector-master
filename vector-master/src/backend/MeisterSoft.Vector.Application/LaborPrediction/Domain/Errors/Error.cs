using Newtonsoft.Json;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public abstract class Error
    {
        [JsonIgnore]
        public abstract ErrorType Type { get; }
    }
}
