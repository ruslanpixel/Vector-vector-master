namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class ParseFormulaError : Error
    {
        public override ErrorType Type => ErrorType.Parse;

        public string Message { get; set; }
    }
}
