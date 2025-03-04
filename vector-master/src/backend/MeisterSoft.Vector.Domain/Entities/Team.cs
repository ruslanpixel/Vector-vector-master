using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Extensions;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Entities
{
    //todo: убрать  = new HashSet<...>(); из Team
    public sealed class Team : Entity
    {
        public string Name { get; private set; }

        public ICollection<UserTeam> Users { get; private set; } = new HashSet<UserTeam>();

        public ICollection<StageTeamRelation> StageTeamRelations { get; private set; } = new HashSet<StageTeamRelation>();

        public ICollection<StageMarkTeamRelation> StageMarkTeamRelations { get; private set; }

        private Team()
        {

        }

        public Team(string name)
        {
            Name = name;

            Users = new List<UserTeam>();
            StageTeamRelations = new List<StageTeamRelation>();
            StageMarkTeamRelations = new List<StageMarkTeamRelation>();
        }

        internal void ChangeName(string name)
        {
            DomainAsserts.NotNull(name);

            Name = name;
        }

        public void Delete()
        {
            //todo: добавить проверку можно ли удалять
            //todo: удалять relations

            IsDeleted = true;
        }

        public void UpdateUsers(IEnumerable<Guid> userIds)
        {
            this.Included(e => e.Users);

            this.UpdateRelations(
                relationsCollectionSelector: e => e.Users,
                secondEntityIdSelector: r => r.UserId,
                relationFactory: teamId => new UserTeam(this, teamId),
                secondEntityIds: userIds);
        }
    }
}
