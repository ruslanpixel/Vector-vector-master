using System;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos
{
    public class UserWithProviderName
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string DisplayName { get; set; }

        public bool HasRoles { get; set; }

        public string ProviderName { get; set; }
    }
}