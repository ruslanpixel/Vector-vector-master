using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.Models.MarkParameters
{
    public class UpdateMarkParameterModel : IMarkParameterDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Unit { get; set; }

        public MarkParameterType Type { get; set; }

        public string VariableName { get; set; }

        public KeyValuePair<string, int>[] AvailableValues { get; set; }

        public Guid MarkId { get; set; }
    }
}
