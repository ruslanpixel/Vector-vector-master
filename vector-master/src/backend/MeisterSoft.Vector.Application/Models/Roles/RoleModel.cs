using MeisterSoft.Vector.Domain;
using System;

namespace MeisterSoft.Vector.Application.Models
{
    public class RoleModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public PermissionModel[] Permissions { get; set; }

        public bool IsPredefined => VectorRole.IsPredefinedRole(Name);

        public string DefaultPage { get; set; }
    }
}
