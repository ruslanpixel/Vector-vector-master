using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum CannotCalculateFormulaReason
    {
        DivisionByZero,
        Other,
        IsNaN,
        IsInfinity
    }
}