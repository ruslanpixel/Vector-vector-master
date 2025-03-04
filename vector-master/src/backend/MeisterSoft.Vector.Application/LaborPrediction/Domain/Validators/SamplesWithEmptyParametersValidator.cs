using MeisterSoft.Vector.Application.LaborPrediction.Domain.Errors;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators
{
    public sealed class SamplesWithEmptyParametersValidator
    {
        public SamplesWithEmptyParametersError GetError(
            Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>> markParametersWithValuesByStageMarks)
        {
            var stageMarksWithNotSetValues = markParametersWithValuesByStageMarks
                .Where(markParametersWithValuesByStageMark => markParametersWithValuesByStageMark.Value
                    .Any(v => v.Value == null))
                .ToArray();

            if (stageMarksWithNotSetValues.Count() > 0)
            {
                var stageMarksWithCounts = stageMarksWithNotSetValues.Select(stageMarkWithNotSetValues =>
                (
                    stageMarkWithNotSetValues.Key,
                    stageMarkWithNotSetValues.Value.Count(value => value.Value == null)
                )
                ).ToArray();

                return new SamplesWithEmptyParametersError
                {
                    StageMarks = stageMarksWithCounts.ToArray()
                };
            }

            return null;
        }
    }
}
