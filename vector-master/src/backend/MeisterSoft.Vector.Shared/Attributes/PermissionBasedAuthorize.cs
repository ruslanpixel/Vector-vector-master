using Microsoft.AspNetCore.Authorization;

namespace MeisterSoft.Vector.Api
{
    public sealed class PermissionBasedAuthorize : AuthorizeAttribute
    {
        public string[] PermissionNames { get; }

        public PermissionBasedAuthorize(params string[] permissionNames)
        {
            PermissionNames = permissionNames;
        }
    }
}
