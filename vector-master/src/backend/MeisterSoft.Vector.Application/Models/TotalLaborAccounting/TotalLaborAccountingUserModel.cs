using System;

namespace MeisterSoft.Vector.Application.Models.TotalLaborAccounting
{
    public class TotalLaborAccountingUserModel
    {
        public Guid UserId { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalAcceptedActualMinutes { get; set; }

        public int TotalNotAcceptedActualMinutes { get; set; }
    }
}
