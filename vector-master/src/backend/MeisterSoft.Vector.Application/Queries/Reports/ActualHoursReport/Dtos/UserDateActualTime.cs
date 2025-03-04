using System;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos
{
    public class UserDateActualTime
    {
        public Guid UserId { get; set; }

        public int ActualMinutes { get; set; }

        public DateTime Date { get; set; }
    }
}