using System;

namespace MeisterSoft.Vector.Application.LaborAccounting.Models
{
    public class GetTaskCardInfoQueryModel
    {
        public Guid UserTaskId { get; set; }

        public DateTime Date { get; set; }
    }
}
