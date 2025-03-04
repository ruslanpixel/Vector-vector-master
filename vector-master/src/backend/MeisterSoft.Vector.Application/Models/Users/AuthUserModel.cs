using System;
using System.Collections.Generic;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class AuthUserModel
    {
        public Guid Id { get; set; }
        

        public string DisplayName => LastName + " " + FirstName;
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTime Birthday { get; set; }
        public string UserType { get; set; }
        public bool IsDisabled { get; set; }

        public Guid? ProviderId { get; set; }

        public IEnumerable<RoleModel> Roles { get; set; } = new HashSet<RoleModel>();
    }
}
