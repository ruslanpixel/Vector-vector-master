using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators
{
    public sealed class ParseFormulaValidator
    {
        private readonly IFormulaCalculator _formulaCalculator;

        public ParseFormulaValidator(IFormulaCalculator formulaCalculator)
        {
            _formulaCalculator = formulaCalculator;
        }

        public ParseFormulaError GetError(string formula, IReadOnlyCollection<string> variableNames)
        {
            if (formula == null)
                return null;

            bool canBeCalculate = _formulaCalculator.CanBeParse(formula, variableNames, out var message);

            if (canBeCalculate == false)
                return CreateParseError(message);

            return null;
        }

        private ParseFormulaError CreateParseError(string message)
        {
            return new ParseFormulaError
            {
                Message = message
            };
        }
    }
}
