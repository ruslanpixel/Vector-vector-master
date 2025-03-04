using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using System;

namespace MeisterSoft.Vector.Application.Models.StageMasks
{
    public class GetLaborPredictModel
    {
        public Guid MarkId { get; set; }

        public Guid? StageMarkId { get; set; }

        public ParameterValueModel[] Values { get; set; }
    }
}
