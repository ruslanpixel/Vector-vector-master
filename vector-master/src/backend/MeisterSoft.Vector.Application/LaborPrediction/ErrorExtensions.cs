using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents;
using MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents;
using System;
using System.Linq;
using static MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents
    .CannotCalculateFormulaErrorContentModel;

namespace MeisterSoft.Vector.Application.LaborPrediction
{
    public static class ErrorExtensions
    {
        public static BaseErrorContentModel ToContent(this Error error)
        {
            if (error is TooFewSamplesError tooFewSamplesError)
                return new TooFewSamplesErrorContentModel
                {
                    ActualCount = tooFewSamplesError.ActualCount,
                    RequiredCount = tooFewSamplesError.RequiredCount
                };

            if (error is SamplesWithEmptyParametersError samplesWithEmptyParametersError)
                return new SamplesWithEmptyParametersErrorContentModel
                {
                    StageMarks = samplesWithEmptyParametersError.StageMarks
                };

            throw new ArgumentException($"This error type '{error.GetType().Name}' not supported.");
        }

        public static BaseFormulaErrorContentModel ToFormulaContent(this Error error)
        {
            if (error is CannotCalculateFormulaError cannotCalculateFormulaError)
                return new CannotCalculateFormulaErrorContentModel
                {
                    StageMarks = cannotCalculateFormulaError.StageMarks
                };

            if (error is ContainsNonexistentVariableNamesError containsNonexistentVariableNamesError)
                return new ContainsNonexistentVariableNamesFormulaErrorContentModel
                {
                    NonexistentVariableNames = containsNonexistentVariableNamesError.NonexistentVariableNames
                };

            if (error is ContainsNotAllEnabledVariableNamesError containsNotAllEnabledVariableNamesError)
                return new ContainsNotAllEnabledVariableNamesFormulaErrorContentModel
                {
                    RequiredVariableNames = containsNotAllEnabledVariableNamesError.RequiredVariableNames
                };

            if (error is InvalidCharactersFormulaError invalidCharactersFormulaError)
                return new InvalidCharactersFormulaErrorContentModel
                {
                    InvalidCharacters = invalidCharactersFormulaError.InvalidCharacters
                };

            if (error is NotSetFormulaError notSetFormulaError)
                return new NotSetFormulaErrorContentModel
                {

                };

            if (error is ParseFormulaError parseFormulaError)
                return new ParseFormulaErrorContentModel
                {
                    Message = parseFormulaError.Message
                };

            throw new ArgumentException($"This error type '{error.GetType().Name}' not supported.");
        }
    }
}
