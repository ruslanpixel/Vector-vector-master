using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators
{
    public sealed class ContainsNonexistentVariableNamesValidator
    {
        public ContainsNonexistentVariableNamesError GetError(string formula,
            IReadOnlyCollection<string> variableNames)
        {
            if (formula == null)
                return null;

            var variableNamesFromFormula = Formula.GetVariableNames(formula);
            var nonexistentVariableNames = variableNamesFromFormula
                // filter consts
                .Where(variableNameFromFormula => !double.TryParse(variableNameFromFormula, NumberStyles.Any, CultureInfo.InvariantCulture, out var _))
                .Distinct()
                .ToList();

            foreach (var variableName in variableNames)
            {
                if (nonexistentVariableNames.Contains(variableName))
                    nonexistentVariableNames.Remove(variableName);
            }

            if (nonexistentVariableNames.Any())
                return CreateContainsNonexistentVariableNamesError(
                    nonexistentVariableNames);

            return null;
        }

        private ContainsNonexistentVariableNamesError CreateContainsNonexistentVariableNamesError(
            IEnumerable<string> nonexistentVariableNames)
        {
            return new ContainsNonexistentVariableNamesError
            {
                NonexistentVariableNames = nonexistentVariableNames.ToArray()
            };
        }
    }
}
