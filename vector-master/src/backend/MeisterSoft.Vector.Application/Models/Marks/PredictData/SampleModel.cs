using System;

namespace MeisterSoft.Vector.Application.Models.Marks.PredictData
{
    public class SampleModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; }

        public Guid StageId { get; set; }

        public string StageName { get; set; }

        public Guid StageMarkId { get; set; }

        public int TotalActualMinutes { get; set; }
    }
}
