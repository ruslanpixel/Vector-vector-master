using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Shared;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Permissions;
using System.Collections.Generic;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Permission;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Extensions;

namespace MeisterSoft.Vector.Api
{
    public sealed class AuthInitializer
    {
        private readonly IAuthClientFacade _authClientFacade;
        private readonly IRolesClient _rolesClient;
        private readonly IPermissionsRelationsByRoleClient _permissionsRelationsByRoleClient;
        private readonly IPermissionsClient _permissionsClient;
        private readonly InitializerUserAccountSetting _initializerUserAccountSetting;

        public AuthInitializer(
            IAuthClientFacade authClientFacade,
            IRolesClient rolesClient,
            IPermissionsRelationsByRoleClient permissionsRelationsByRoleClient,
            IPermissionsClient permissionsClient,
            IOptions<InitializerUserAccountSetting> InitializerUserAccountSettingOptions)
        {
            _authClientFacade = authClientFacade;
            _rolesClient = rolesClient;
            _permissionsRelationsByRoleClient = permissionsRelationsByRoleClient;
            _permissionsClient = permissionsClient;
            _initializerUserAccountSetting = InitializerUserAccountSettingOptions.Value;
        }

        public async Task Initialize()
        {
            var hiddenSystemAdminCredentials = new LoginModel
            {
                Username = _initializerUserAccountSetting.Username,
                Password = _initializerUserAccountSetting.Password
            };

            TokensModel tokens = await _authClientFacade.LoginAsync(hiddenSystemAdminCredentials);

            var existentRoleNames = (await _authClientFacade.GetAllRoles(tokens.AccessToken))
                .Select(roleModel => roleModel.Name)
                .ToArray();

            foreach (string roleName in VectorRole.AllRoles())
            {
                if (existentRoleNames.Contains(roleName) == false)
                    await _authClientFacade.AddRoleAsync(roleName, tokens.AccessToken);
            }

            _rolesClient.SetJwtToken(tokens.AccessToken);
            _permissionsClient.SetJwtToken(tokens.AccessToken);
            _permissionsRelationsByRoleClient.SetJwtToken(tokens.AccessToken);

            await CreatePermissions();
            await AssignPermissionsToSystemRoles();
        }

        private async Task CreatePermissions()
        {
            var permissionsToCraete = new List<PermissionClientInfo>();

            var existentPermissions = await _permissionsClient.GetPermissions();

            foreach (var permissionName in Permissions.GetPermissionNames())
                foreach (var permissionType in Permissions.GetPermissionTypes(permissionName))
                    if (existentPermissions.NotAny(
                existentPermission => existentPermission.Name == permissionName
                && existentPermission.Type == permissionType))
                        permissionsToCraete.Add(new PermissionClientInfo(permissionName, permissionType, entityId: null));

            if (permissionsToCraete.Any())
                await _permissionsClient.CreateMany(permissionsToCraete);
        }

        private async Task AssignPermissionsToSystemRoles()
        {
            var roles = await _rolesClient.GetAll();
            var permissions = await _permissionsClient.GetPermissions();

            foreach (var roleName in VectorRole.AllRoles())
            {
                var roleId = roles.First(role => role.Name == roleName).Id;

                var permissionNamesByRole = PredefinedRolePermissions.Role[roleName];

                var pemissionIds = new List<Guid>();
                foreach (var permissionName in permissionNamesByRole)
                {
                    var existentPermission = permissions
                        .FirstOrDefault(permission => $"{permission.Name}.{permission.Type}" == permissionName);
                    if (existentPermission != null)
                        pemissionIds.Add(existentPermission.Id);
                }

                if (pemissionIds.Any())
                    await _permissionsRelationsByRoleClient.SyncPermissionsWithRole(pemissionIds, roleId);
            }
        }
    }
}
