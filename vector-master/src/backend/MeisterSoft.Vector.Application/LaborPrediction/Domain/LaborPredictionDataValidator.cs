using MeisterSoft.Common;
using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    public sealed class LaborPredictionDataValidator
    {
        private readonly NotSetFormulaValidator _notSetFormulaValidator;
        private readonly InvalidCharactersValidator _invalidCharactersValidator;
        private readonly ContainsNotAllEnabledVariableNamesValidator _containsNotAllEnabledVariableNamesValidator;
        private readonly ContainsNonexistentVariableNamesValidator _containsNonexistentVariableNamesValidator;
        private readonly ParseFormulaValidator _parseFormulaValidator;
        private readonly FormulaCalculateValidator _formulaCalculateValidator;
        private readonly MinSamplesCountErrorValidator _minSamplesCountErrorValidator;
        private readonly SamplesWithEmptyParametersValidator _samplesWithEmptyParametersValidator;

        public LaborPredictionDataValidator(
            NotSetFormulaValidator notSetFormulaValidator,
            InvalidCharactersValidator invalidCharactersValidator,
            ContainsNotAllEnabledVariableNamesValidator containsNotAllEnabledVariableNamesValidator,
            ContainsNonexistentVariableNamesValidator containsNonexistentVariableNamesValidator,
            ParseFormulaValidator parseFormulaValidator,
            FormulaCalculateValidator formulaCalculateValidator,
            MinSamplesCountErrorValidator minSamplesCountErrorValidator,
            SamplesWithEmptyParametersValidator samplesWithEmptyParametersValidator)
        {
            _minSamplesCountErrorValidator = minSamplesCountErrorValidator;
            _samplesWithEmptyParametersValidator = samplesWithEmptyParametersValidator;
            _notSetFormulaValidator = notSetFormulaValidator;
            _invalidCharactersValidator = invalidCharactersValidator;
            _containsNotAllEnabledVariableNamesValidator = containsNotAllEnabledVariableNamesValidator;
            _containsNonexistentVariableNamesValidator = containsNonexistentVariableNamesValidator;
            _parseFormulaValidator = parseFormulaValidator;
            _formulaCalculateValidator = formulaCalculateValidator;
        }

        public IEnumerable<Error> GetErrors(LaborPredictionData data)
        {
            var errors = new List<Error>();

            errors.AddIfNotNull(
                _minSamplesCountErrorValidator.GetError(data.MarkParametersWithValuesByStageMarks),
                _samplesWithEmptyParametersValidator.GetError(data.MarkParametersWithValuesByStageMarks));

            var formulaErrors = GetErrors(data.Formula, data.IsEnabled,
                data.MarkParametersWithValuesByStageMarks, data.MarkParameters);

            errors.AddIfNotNull(formulaErrors);

            return errors;
        }

        private IEnumerable<Error> GetErrors(string formula, bool isEnabled,
           Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>> markParametersWithValuesByStageMarks,
           (Guid MarkParameterId, string VariableName)[] markParameters)
        {
            if (isEnabled)
            {
                var variableNames = markParameters
                    .Select(markParameter => markParameter.VariableName)
                    .ToArray();

                var formulaErrors = new List<Error>();

                formulaErrors.AddIfNotNull(
                   _notSetFormulaValidator.GetError(formula),
                   _invalidCharactersValidator.GetError(formula),
                   _containsNotAllEnabledVariableNamesValidator.GetError(formula, variableNames),
                   _containsNonexistentVariableNamesValidator.GetError(formula, variableNames));

                if (formulaErrors.NotAny())
                    formulaErrors.AddIfNotNull(_parseFormulaValidator.GetError(formula, variableNames));
              
                if (formulaErrors.Any())
                    return formulaErrors;

                var formulaCalculateError = _formulaCalculateValidator.GetError(formula, markParameters,
                    markParametersWithValuesByStageMarks);

                if (formulaCalculateError != null)
                    return new[] { formulaCalculateError };
            }

            return new Error[] { };
        }
    }
}
