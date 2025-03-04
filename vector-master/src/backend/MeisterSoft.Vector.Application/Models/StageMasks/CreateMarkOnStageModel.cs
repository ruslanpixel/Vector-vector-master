using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace MeisterSoft.Vector.Application.Models.StageMasks
{
    public class CreateMarkOnStageModel : ICreateStageMarkDto
    {
        [Required]
        public Guid? MarkId { get; set; }

        public string Description { get; set; }

        [Required]
        public DateRangeModel DateRange { get; set; }

        [Required]
        public Guid[] DocumentIds { get; set; }

        public decimal Labor { get; set; }

        [Required]
        public ParameterValueModel[] Values { get; set; }

        Period ICreateStageMarkDto.Period => new Period(DateRange.Start.Value, DateRange.End.Value);

        (Guid markParameterId, int? value)[] ICreateStageMarkDto.ParameterValues
            => Values.Select(pv => (pv.MarkParameterId, pv.Value)).ToArray();

        Mark ICreateStageMarkDto.Mark { get; set; }
    }
}
