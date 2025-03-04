using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain;

namespace MeisterSoft.Vector.Application.Infrastructure.Services
{
    [Obfuscation(Exclude = true)]
    public class CurrentUserInfo
    {
        public Guid Id { get; set; }

        public string DisplayName { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string UserType { get; set; }

        public IEnumerable<RoleModel> Roles { get; set; } = new HashSet<RoleModel>();

        public string Token { get; set; }

        public IReadOnlyCollection<string> Permissions { get; set; }

        public bool IsProjectMananger()
        {
            return Roles.Select(r => r.Name).Contains(VectorRole.ProjectManager);
        }

        public bool IsTeamleader()
        {
            return Roles.Select(r => r.Name).Contains(VectorRole.Teamleader);
        }

        public bool IsDirector()
        {
            return Roles.Select(r => r.Name).Contains(VectorRole.Director);
        }

        public bool IsEconomist()
        {
            return Roles.Select(r => r.Name).Contains(VectorRole.Economist);
        }

        public bool IsOnlyTeamleader()
        {
            return HasOnlyOneRole() && IsTeamleader();
        }

        public bool HasPermission(string permission)
        {
            return Permissions.Any(p => p == permission);
        }

        private bool HasOnlyOneRole()
        {
            return Roles.Count() == 1;
        }
    }
}
