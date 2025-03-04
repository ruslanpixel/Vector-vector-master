using MeisterSoft.Vector.Application.LaborPrediction.Models.StageMarkErrorTree;
using Newtonsoft.Json;
using System;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models.ErrorContents
{
    public class SamplesWithEmptyParametersErrorContentModel : BaseErrorContentModel
    {
        public ProjectModel[] Tree { get; set; }

        [JsonIgnore()]
        public (Guid StageMarkId, int NotSetValuesCount)[] StageMarks { get; set; }
    }
}