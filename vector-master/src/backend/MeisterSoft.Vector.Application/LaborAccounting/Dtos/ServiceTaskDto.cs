using System;

namespace MeisterSoft.Vector.Application.LaborAccounting.Dtos
{
    internal class ServiceTaskDto
    {
        public Guid TaskId { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
    }
}
