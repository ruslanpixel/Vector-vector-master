using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators
{
    public sealed class ContainsNotAllEnabledVariableNamesValidator
    {
        public ContainsNotAllEnabledVariableNamesError GetError(string formula,
            IReadOnlyCollection<string> variableNames)
        {
            if (formula == null)
                return null;

            var variableNamesFromFormula = Formula.GetVariableNames(formula);
            var requiredVariableNames = variableNames.ToList();
            foreach (var variableNameFromFormula in variableNamesFromFormula)
            {
                if (requiredVariableNames.Contains(variableNameFromFormula))
                    requiredVariableNames.Remove(variableNameFromFormula);
            }

            if (requiredVariableNames.Any())
                return CreateContainsNotAllEnabledVariableNamesError(
                    requiredVariableNames);

            return null;
        }

        private ContainsNotAllEnabledVariableNamesError CreateContainsNotAllEnabledVariableNamesError(
            IEnumerable<string> requiredVariableNames)
        {
            return new ContainsNotAllEnabledVariableNamesError
            {
                RequiredVariableNames = requiredVariableNames.ToArray()
            };
        }
    }
}
