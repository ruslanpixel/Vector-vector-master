using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Services
{
    public sealed class TeamsService
    {
        public void UpdateUsers(Team team, IEnumerable<Guid> userIds)
        {
            if (team is null)
                throw new ArgumentNullException(nameof(team));

            if (userIds is null)
                throw new ArgumentNullException(nameof(userIds));

            team.UpdateUsers(userIds);
        }

        public void ChangeName(Team team, string name)
        {
            if (team is null)
                throw new ArgumentNullException(nameof(team));

            if (name is null)
                throw new ArgumentNullException(nameof(name));

            team.ChangeName(name);
        }
    }
}
