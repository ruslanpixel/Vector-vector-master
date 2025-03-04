using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators
{
    public sealed class MinSamplesCountErrorValidator
    {
        public const int RequiredMinSamplesCount = 3;

        public TooFewSamplesError GetError(
            Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>> markParametersWithValuesByStageMarks)
        {
            int actualCount = markParametersWithValuesByStageMarks.Count;

            if (actualCount < RequiredMinSamplesCount)
                return CreateTooFewSamplesError(actualCount, RequiredMinSamplesCount);

            return null;
        }

        private TooFewSamplesError CreateTooFewSamplesError(int actualCount, int requiredCount)
        {
            return new TooFewSamplesError
            {
                ActualCount = actualCount,
                RequiredCount = requiredCount
            };
        }
    }
} 
