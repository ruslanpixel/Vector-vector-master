using System;

namespace MeisterSoft.Vector.Application.Models.TotalLaborAccounting
{
    public class TotalLaborAccountingTeamModel
    {
        public Guid? TeamId { get; set; }

        public string TeamName { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalAcceptedActualMinutes { get; set; }

        public int TotalNotAcceptedActualMinutes { get; set; }
    }
}
