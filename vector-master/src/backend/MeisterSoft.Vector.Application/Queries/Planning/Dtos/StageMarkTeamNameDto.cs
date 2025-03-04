using System;

namespace MeisterSoft.Vector.Application.Queries.Planning.Dtos
{
    public class StageMarkTeamNameDto
    {
        public Guid StageMarkId { get; set; }

        public Guid TeamId { get; set; }

        public string TeamName { get; set; }
    }
}
