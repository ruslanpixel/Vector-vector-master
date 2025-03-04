using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using MeisterSoft.Vector.Application.LaborPrediction.Models.StageMarkErrorTree;
using Newtonsoft.Json;
using System;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models.FormulaErrorContents
{
    public class CannotCalculateFormulaErrorContentModel : BaseFormulaErrorContentModel
    {
        public ProjectModel[] Tree { get; set; }

        [JsonIgnore]
        public (Guid StageMarkId, CannotCalculateFormulaReason Reason)[] StageMarks { get; set; }
    }
}
