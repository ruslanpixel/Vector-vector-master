using MeisterSoft.Common.Auth.Client.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Shared.Extensions
{
    public static class AuthClientsExtensions
    {
        public static IServiceCollection AddAuthClients(this IServiceCollection services, string authUrl)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            services.AddIdentityClient(a =>
            {
                a.BaseAddress = authUrl;
                a.UserClientPath = "/api/Users/";
                a.AccountClientPath = "/api/Accounts/";
                a.RoleClientPath = "/api/Roles/";
                a.AuthenticationClientPath = "/api/Auth/";
                a.SecretKeyClientPath = "/api/SecretKeys/";
                a.PermissionClientPath = "/api/Permissions/";
                a.PermissionRelationsClientPath = "/api/PermissionRelations/";
                a.GroupClientPath = "/api/Groups/";
                a.GroupRelationClientPath = "/api/GroupReferences/";
                a.ProviderClientPath = "/api/Providers/";
                a.LdapProviderClientPath = "/api/Providers/Ldap/";
                a.RoleRelationsClientPath = "/api/RoleRelations/";
                a.PermissionsRelationsByRoleClientPath = "/api/PermissionsRelationsByRole/";
            });

            return services;
        }
    }
}
