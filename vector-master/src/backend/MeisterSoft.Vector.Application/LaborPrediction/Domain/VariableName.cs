namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public static class VariableName
    {
        public static string Normalize(string variableName)
        {
            return variableName?.Trim().ToLower();
        }
    }
}
