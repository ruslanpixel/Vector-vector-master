using System;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class SamplesWithEmptyParametersError : Error
    {
        public override ErrorType Type => ErrorType.SamplesWithEmptyParameters;


        public (Guid StageMarkId, int NotSetValuesCount)[] StageMarks { get; set; }
    }
}
