using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction
{
    public static class ErrorTypeExtensions
    {
        public static bool IsErrorType(this ErrorType errorType, params ErrorType[] errorTypesToEqual)
        {
            return errorTypesToEqual
                .Any(currentErrorType => currentErrorType == errorType);
        }

        public static bool IsParameterErrorType(this ErrorType errorType)
        {
            return errorType.IsErrorType(
                ErrorType.TooFewSamples,
                ErrorType.SamplesWithEmptyParameters);
        }

        public static bool IsFormulaErrorType(this ErrorType errorType)
        {
            return errorType.IsErrorType(
                    ErrorType.NotSetFormula,
                    ErrorType.InvalidCharacters,
                    ErrorType.Parse,
                    ErrorType.ContainsNotAllEnabledVariableNames,
                    ErrorType.ContainsNonexistentVariableNames,
                    ErrorType.CannotCalculate);
        }

        public static ViewErrorType ToViewErrorType(this ErrorType errorType)
        {
            switch (errorType)
            {
                case ErrorType.TooFewSamples:
                    return ViewErrorType.TooFewSamples;
                case ErrorType.SamplesWithEmptyParameters:
                    return ViewErrorType.SamplesWithEmptyParameters;
                default:
                    throw new ArgumentException($"Cannot convert '{errorType}' of type " +
                        $"'{nameof(ErrorType)}' to type '{nameof(ViewErrorType)}'");
            }
        }

        public static ViewFormulaErrorType ToViewFormulaErrorType(this ErrorType errorType)
        {
            switch (errorType)
            {
                case ErrorType.NotSetFormula:
                    return ViewFormulaErrorType.NotSet;
                case ErrorType.InvalidCharacters:
                    return ViewFormulaErrorType.InvalidCharacters;
                case ErrorType.Parse:
                    return ViewFormulaErrorType.Parse;
                case ErrorType.ContainsNotAllEnabledVariableNames:
                    return ViewFormulaErrorType.ContainsNotAllEnabledVariableNames;
                case ErrorType.ContainsNonexistentVariableNames:
                    return ViewFormulaErrorType.ContainsNonexistentVariableNames;
                case ErrorType.CannotCalculate:
                    return ViewFormulaErrorType.CannotCalculate;
                default:
                    throw new ArgumentException($"Cannot convert '{errorType}' of type " +
                       $"'{nameof(ErrorType)}' to type '{nameof(ViewFormulaErrorType)}'");
            }
        }
    }
}
