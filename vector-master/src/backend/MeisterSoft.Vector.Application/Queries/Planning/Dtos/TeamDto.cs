using System;

namespace MeisterSoft.Vector.Application.Queries.Planning.Dtos
{
    public class TeamDto : IEquatable<TeamDto>
    {
        public Guid TeamId { get; set; }

        public string TeamName { get; set; }

        public TeamDto(Guid teamId, string teamName)
        {
            TeamId = teamId;
            TeamName = teamName;
        }

        public bool Equals(TeamDto other)
        {
            return TeamId == other.TeamId;
        }
    }
}
