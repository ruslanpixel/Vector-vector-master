using System;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models.StageMarkErrorTree
{
    public class StageModel
    {
        public Guid StageId { get; set; }
        public string StageName { get; set; }
        public StageMarkModel[] StageMarks { get; set; }
    }
}
