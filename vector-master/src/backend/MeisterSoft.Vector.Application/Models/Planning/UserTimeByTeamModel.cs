using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class UserTimeByTeamModel
    {
        public Guid UserId { get; set; }

        public int TotalPlannedMinutes { get; set; }

        public int TotalMinutes { get; set; }

        public UserTimeByTeamModel()
        {

        }

        public UserTimeByTeamModel(Guid userId)
        {
            UserId = userId;
        }
    }
}
