using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators
{
    public sealed class NotSetFormulaValidator
    {
        public NotSetFormulaError GetError(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula))
                return CreateNotSetFormulaError();

            return null;
        }

        private NotSetFormulaError CreateNotSetFormulaError()
        {
            return new NotSetFormulaError
            {

            };
        }
    }
}
