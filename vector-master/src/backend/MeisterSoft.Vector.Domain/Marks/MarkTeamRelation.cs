using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Marks
{
    public class MarkTeamRelation : Entity, IEntityRelation
    {
        public Guid MarkId { get; private set; }
        public Mark Mark { get; private set; }

        public Guid TeamId { get; private set; }
        public Team Team { get; private set; }

        private MarkTeamRelation()
        {

        }

        public MarkTeamRelation(Guid markId, Guid teamId)
        {
            MarkId = markId;
            TeamId = teamId;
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
