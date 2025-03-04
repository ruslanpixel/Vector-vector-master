using MeisterSoft.Vector.Domain.Marks;
using System;

namespace MeisterSoft.Vector.Domain.Dtos
{
    public interface ICreateStageMarkDto
    {
        string Description { get; }

        Guid[] DocumentIds { get; }

        Period Period { get; }

        decimal Labor { get; }

        (Guid markParameterId, int? value)[] ParameterValues { get; }

        Guid? MarkId { get; set; }

        Mark Mark { get; set; }
    }
}
