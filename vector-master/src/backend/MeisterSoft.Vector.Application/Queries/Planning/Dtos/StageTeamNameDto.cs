using System;

namespace MeisterSoft.Vector.Application.Queries.Planning.Dtos
{
    public class StageTeamNameDto : IEquatable<StageTeamNameDto>
    {
        public Guid StageId { get; set; }

        public Guid? TeamId { get; set; } //todo: убрать nullable

        public string TeamName { get; set; }

        public bool Equals(StageTeamNameDto other)
        {
            return StageId == other.StageId && TeamId == other.TeamId;
        }
    }
}
