using MeisterSoft.Vector.Domain;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Api
{
    public sealed class RoleBasedAuthorizeAttribute : AuthorizeAttribute
    {
        public RoleBasedAuthorizeAttribute(params string[] roles)
        {
            if (roles == null || roles.Length == 0)
                roles = VectorRole.AllRoles().ToArray();

            ValidateUniqueRoles(roles);
            ValidateExistentRoles(roles);

            Roles = string.Join(',', roles);
        }

        private static void ValidateUniqueRoles(IEnumerable<string> roles)
        {
            if (roles.Count() != roles.Distinct().Count())
                throw new ArgumentException("The list of roles must be unique!");
        }

        private static void ValidateExistentRoles(IEnumerable<string> roles)
        {
            foreach (var role in roles)
            {
                if (VectorRole.IsDefined(role) == false)
                    throw new ArgumentException("There is no such role in the system.");
            }
        }
    }
}
