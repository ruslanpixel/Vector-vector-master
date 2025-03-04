using System;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors
{
    public sealed class CannotCalculateFormulaError : Error
    {
        public override ErrorType Type => ErrorType.CannotCalculate;

        public (Guid StageMarkId, CannotCalculateFormulaReason Reason)[] StageMarks { get; set; }
    }
}
