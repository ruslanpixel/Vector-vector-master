using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ViewFormulaErrorType
    {
        NotSet,
        InvalidCharacters,
        Parse,
        ContainsNotAllEnabledVariableNames,
        ContainsNonexistentVariableNames,
        CannotCalculate
    }
}
