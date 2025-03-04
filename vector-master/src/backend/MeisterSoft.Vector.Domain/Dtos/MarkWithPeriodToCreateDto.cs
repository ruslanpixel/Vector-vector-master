using MeisterSoft.Vector.Domain.Marks;
using System;

namespace MeisterSoft.Vector.Domain.Dtos
{
    //todo: удалить
    public class MarkWithPeriodToCreateDto
    {
        public Mark Mark { get; }

        public Period Period { get; }

        public string Description { get; }

        public Guid[] DocumentIds { get; }

        public decimal Labor { get; }

        public MarkWithPeriodToCreateDto(Mark mark, Period period, string description, Guid[] documentIds, decimal labor)
        {
            Mark = mark;
            Period = period;
            Description = description;
            DocumentIds = documentIds;
            Labor = labor;
        }
    }
}
