using System;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos
{
    public class UserAcualHoursRecord
    {
        public Guid UserId { get; set; }

        public string ProviderName { get; set; }

        public string UserName { get; set; }

        public string DisplayName { get; set; }

        public DateTime Date { get; set; }

        public int ActualMinutes { get; set; }
    }
}