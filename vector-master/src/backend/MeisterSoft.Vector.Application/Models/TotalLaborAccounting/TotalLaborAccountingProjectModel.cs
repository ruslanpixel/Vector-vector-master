using System;

namespace MeisterSoft.Vector.Application.Models.TotalLaborAccounting
{
    public class TotalLaborAccountingProjectModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalAcceptedActualMinutes { get; set; }

        public int TotalNotAcceptedActualMinutes { get; set; }
    }
}
