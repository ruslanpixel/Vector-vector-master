using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators
{
    public sealed class InvalidCharactersValidator
    {
        public InvalidCharactersFormulaError GetError(string formula)
        {
            if (formula == null)
                return null;

            var invalidCharacters = Formula.GetInvalidCharacters(formula);

            if (invalidCharacters.Any())
                return CreateInvalidCharactersError(invalidCharacters);

            return null;
        }

        private InvalidCharactersFormulaError CreateInvalidCharactersError(
            IEnumerable<char> invalidCharacters)
        {
            return new InvalidCharactersFormulaError
            {
                InvalidCharacters = invalidCharacters.ToArray()
            };
        }
    }
}
