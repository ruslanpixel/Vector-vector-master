using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class MethodPermission : Entity
    {
        public string Name { get; set; }

        public ICollection<Permission> Permissions { get; set; } = new HashSet<Permission>();

        public Guid ControllerId { get; set; }
        public ControllerPermission Controller { get; set; }
    }
}
