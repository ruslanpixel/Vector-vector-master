using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class UserTeam : Entity, IEntityRelation
    {
        public Guid UserId { get; private set; }

        public Guid TeamId { get; private set; }

        public Team Team { get; private set; }

        private UserTeam()
        {

        }

        internal UserTeam(Team team, Guid userId)
        {
            TeamId = team.Id;
            Team = team;

            UserId = userId;
        }

        void IEntityRelation.Delete()
        {
            IsDeleted = true;
        }

        void IEntityRelation.Recovery()
        {
            IsDeleted = false;
        }
    }
}
