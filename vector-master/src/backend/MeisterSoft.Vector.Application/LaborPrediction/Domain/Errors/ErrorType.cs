using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ErrorType
    {
        TooFewSamples,
        SamplesWithEmptyParameters,
        NotSetFormula,
        InvalidCharacters,
        Parse,
        ContainsNotAllEnabledVariableNames,
        ContainsNonexistentVariableNames,
        CannotCalculate
    }
}
