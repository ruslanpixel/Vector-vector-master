using System;

namespace MeisterSoft.Vector.Application.LaborPrediction.Models.StageMarkErrorTree
{
    public class ProjectModel
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; }
        public StageModel[] Stages { get; set; }
    }
}
