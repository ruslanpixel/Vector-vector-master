using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ViewErrorType
    {
        TooFewSamples,
        SamplesWithEmptyParameters,
        WrongFormula
    }
}