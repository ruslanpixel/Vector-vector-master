namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class NotSetFormulaError : Error
    {
        public override ErrorType Type => ErrorType.NotSetFormula;
    }
}
