using System;

namespace MeisterSoft.Vector.Application.Models.Planning.TimeFund
{
    public class TimeFundTeamModel
    {
        public Guid TeamId { get; set; }

        public TimeFundUserModel[] Users { get; set; }
    }
}
