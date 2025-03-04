using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction
{
    public sealed class FormulaCalculateValidator
    {
        private readonly IFormulaCalculator _formulaCalculator;

        public FormulaCalculateValidator(IFormulaCalculator formulaCalculator)
        {
            _formulaCalculator = formulaCalculator;
        }

        public CannotCalculateFormulaError GetError(string formula,
            (Guid MarkParameterId, string VariableName)[] markParameters,
            Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>> markParametersWithValuesByStageMarks)
        {
            var formulaCalculateErrors = new List<(Guid StageMarkId, CannotCalculateFormulaReason Reason)>();

            foreach (var markParametersWithValuesByStageMark in markParametersWithValuesByStageMarks)
            {
                var variableValuesByNames = GetVariables(markParameters, markParametersWithValuesByStageMark);

                var canBeCalculate = _formulaCalculator.CanBeCalculate(formula,
                    variableValuesByNames, out var reason);
                if (canBeCalculate == false)
                {
                    formulaCalculateErrors.Add((markParametersWithValuesByStageMark.Key, reason));
                }
            }

            if (formulaCalculateErrors.NotAny())
                return null;

            return new CannotCalculateFormulaError
            {
                StageMarks = formulaCalculateErrors.ToArray()
            };
        }

        private Dictionary<string, int> GetVariables((Guid MarkParameterId, string VariableName)[] markParameters,
            KeyValuePair<Guid, List<(Guid MarkParameterId, int? Value)>> markParametersWithValuesByStageMark)
        {
            var variableValuesByNames = new Dictionary<string, int>();

            foreach (var markParameter in markParameters)
            {
                variableValuesByNames.Add(
                    markParameter.VariableName,
                    markParametersWithValuesByStageMark.Value
                        .First(tuple => tuple.MarkParameterId == markParameter.MarkParameterId)
                        .Value.GetValueOrDefault());
            }

            return variableValuesByNames;
        }
    }
}
