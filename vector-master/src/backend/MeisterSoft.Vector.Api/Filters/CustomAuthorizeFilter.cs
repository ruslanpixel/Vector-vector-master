using MeisterSoft.Common;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Filters
{
    public class CustomAuthorizeFilter : IAsyncAuthorizationFilter
    {
        private readonly IRolesClient _rolesClient;

        public CustomAuthorizeFilter(
            IRolesClient rolesClient)
        {
            _rolesClient = rolesClient;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (MeisterSoft.Vector.Application.StandaloneStubAuth.Enabled)
                return;

            if (IsPermissionBasedAuthorize(context) == false)
                return;

            var userRoleNames = GetRoleNames(context);

            var rolesWithPermissions = await _rolesClient.GetRolesPermissionsByRoles();

            var userPermissionNames = rolesWithPermissions
                .Where(r => userRoleNames.Contains(r.Role.Name))
                .SelectMany(r => r.Permissions)
                .Select(perm => $"{perm.Name}.{perm.Type}")
                .Distinct()
                .ToArray();

            var methodPermissionNames = GetPermissionNames(context);

            // Если в атрибуте PermissionBasedAuthorize задано имя группы пермишенов
            if (methodPermissionNames.Count == 1 && methodPermissionNames.First().Contains(".") == false)
            {
                var name = methodPermissionNames.First();
                var types = Permissions.GetPermissionTypes(name);
                var permissions = types.Select(type => $"{name}.{type}").ToArray();

                foreach (var permission in permissions)
                {
                    if (userPermissionNames.Contains(permission))
                        return;
                }

                context.Result = new ForbidResult();

                return;
            }

            if (userPermissionNames.ContainsAll(methodPermissionNames) == false)
                context.Result = new ForbidResult();
        }

        private bool IsPermissionBasedAuthorize(AuthorizationFilterContext context)
        {
            return GetControllerMethodAttribute<PermissionBasedAuthorize>(context) != null;
        }

        private static IReadOnlyCollection<string> GetPermissionNames(AuthorizationFilterContext context)
        {
            return GetControllerMethodAttribute<PermissionBasedAuthorize>(context).PermissionNames;
        }

        private static TAttribute GetControllerMethodAttribute<TAttribute>(AuthorizationFilterContext context)
            where TAttribute : Attribute
        {
            var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;

            return actionDescriptor.MethodInfo.GetCustomAttribute<TAttribute>();
        }

        private static IReadOnlyCollection<string> GetRoleNames(AuthorizationFilterContext context)
        {
            return context.HttpContext.User.Claims
                .Where(claim => claim.Type == "user_role")
                .Select(claim => claim.Value)
                .ToArray();
        }
    }
}
