using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.Models.MarkParameters
{
    public class MarkParameterModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Unit { get; set; }

        public MarkParameterType Type { get; set; }

        public string VariableName { get; set; }

        public KeyValuePair<string, int>[] AvailableValues { get; set; }

        public Guid MarkId { get; set; }

        public bool IsEnabled { get; set; }

        public MarkParameterModel()
        {

        }

        public MarkParameterModel(MarkParameter markParameter)
        {
            Id = markParameter.Id;
            Name = markParameter.Name;
            Description = markParameter.Description;
            Unit = markParameter.Unit;
            Type = markParameter.Type;
            VariableName = markParameter.VariableName;
            AvailableValues = markParameter.AvailableValues?.ToArray();
            MarkId = markParameter.MarkId;
            IsEnabled = markParameter.IsEnabled;
        }
    }
}
