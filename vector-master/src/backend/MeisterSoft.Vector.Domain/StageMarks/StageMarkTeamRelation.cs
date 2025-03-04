using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkTeamRelation : Entity, IEntityRelation
    {
        public Guid StageMarkId { get; private set; }
        public StageMark StageMark { get; private set; }

        public Guid TeamId { get; private set; }
        public Team Team { get; private set; }

        private StageMarkTeamRelation()
        {

        }

        public StageMarkTeamRelation(Guid stageMarkId, Guid teamId)
        {
            StageMarkId = stageMarkId;
            TeamId = teamId;
        }

        public StageMarkTeamRelation(StageMark stageMark, Team team) : this(stageMark.Id, team.Id)
        {
            StageMark = stageMark;
            Team = team;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

        public void Recovery()
        {
            IsDeleted = false;
        }
    }
}
