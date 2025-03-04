namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class ContainsNonexistentVariableNamesError : Error
    {
        public override ErrorType Type => ErrorType.ContainsNonexistentVariableNames;

        public string[] NonexistentVariableNames { get; set; }
    }
}
