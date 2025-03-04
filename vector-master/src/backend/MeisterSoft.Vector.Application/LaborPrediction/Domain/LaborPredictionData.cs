using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.LaborPrediction.Domain
{
    //todo: возможно каждое св-во сделать lazy
    public sealed class LaborPredictionData
    {
        public bool IsEnabled { get; set; }

        public string Formula { get; set; }
                
        public (Guid MarkParameterId, string VariableName)[] MarkParameters { get; set; }

        public Dictionary<Guid, List<(Guid MarkParameterId, int? Value)>> MarkParametersWithValuesByStageMarks { get; set; }
    }
}