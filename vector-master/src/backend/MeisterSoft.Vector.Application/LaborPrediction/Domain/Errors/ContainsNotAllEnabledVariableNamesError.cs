namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class ContainsNotAllEnabledVariableNamesError : Error
    {
        public override ErrorType Type => ErrorType.ContainsNotAllEnabledVariableNames;

        public string[] RequiredVariableNames { get; set; }
    }
}
