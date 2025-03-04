namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class InvalidCharactersFormulaError : Error
    {
        public override ErrorType Type => ErrorType.InvalidCharacters;

        public char[] InvalidCharacters { get; set; }
    }
}
