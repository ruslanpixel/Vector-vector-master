using System;
using System.Reflection;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.LaborAccounting.Dtos
{
    [Obfuscation(Exclude = true)]
    internal class LaborAccountDataDto
    {
        public Guid TaskId { get; set; }

        public DateTime Date { get; set; }

        public int PlannedMinutes { get; set; }

        public int ActualMinutes { get; set; }

        public int CommentsCount { get; set; }

        public TimesheetStatus Status { get; set; }

        public Guid UserTaskId { get; set; }
    }
}
