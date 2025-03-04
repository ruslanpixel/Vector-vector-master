using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class User
    {
        private readonly IEnumerable<string> _roleNames;

        public User(Guid id, IEnumerable<string> roleNames)
        {
            Id = id;
            _roleNames = roleNames;
        }

        public Guid Id { get; private set; }

        public bool IsProjectManager()
        {
            return _roleNames.Contains(VectorRole.ProjectManager);
        }

        public bool IsTeamleader()
        {
            return _roleNames.Contains(VectorRole.Teamleader);
        }
    }
}
