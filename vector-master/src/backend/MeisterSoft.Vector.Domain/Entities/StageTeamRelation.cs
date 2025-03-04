using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    //todo: убрать nullable
    public sealed class StageTeamRelation : Entity
    {
        public Guid? StageId { get; private set; }
        public Stage Stage { get; private set; }

        public Guid? TeamId { get; private set; }
        public Team Team { get; private set; }

        private StageTeamRelation()
        {

        }

        public StageTeamRelation(Stage stage, Team team)
        {
            StageId = stage.Id;
            Stage = stage;

            TeamId = team.Id;
            Team = team;
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
