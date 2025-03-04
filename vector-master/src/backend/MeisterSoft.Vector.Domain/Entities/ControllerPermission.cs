using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class ControllerPermission : Entity
    {
        public string Name { get; set; }

        public ICollection<MethodPermission> MethodPermissions { get; set; } = new HashSet<MethodPermission>();
    }
}
