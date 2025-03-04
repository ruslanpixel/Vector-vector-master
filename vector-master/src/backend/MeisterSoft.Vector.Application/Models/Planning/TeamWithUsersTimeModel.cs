using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class TeamWithUsersTimeModel
    {
        public Guid TeamId { get; set; }

        public UserTimeByTeamModel[] Users { get; set; }
    }
}
