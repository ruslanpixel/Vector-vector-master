using System;

namespace MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues
{
    public class ParameterValueModel
    {
        public Guid MarkParameterId { get; set; }

        public int? Value { get; set; }

        public ParameterValueModel()
        {

        }

        public ParameterValueModel(Guid markParameterId, int? value)
        {
            MarkParameterId = markParameterId;
            Value = value;
        }
    }
}