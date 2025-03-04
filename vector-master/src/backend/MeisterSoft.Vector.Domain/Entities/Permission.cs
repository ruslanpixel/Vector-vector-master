using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class Permission : Entity
    {
        public ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();

        public Guid MethodId { get; set; }
        public MethodPermission Method { get; set; }
    }
}
