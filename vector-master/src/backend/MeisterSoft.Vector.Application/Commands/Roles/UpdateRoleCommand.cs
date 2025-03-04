using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Permissions;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Roles;
using MeisterSoft.Vector.Application.Models.Roles;
using MeisterSoft.Vector.Application.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Roles
{
    public sealed class UpdateRoleCommand
    {
        private readonly IRolesClient _rolesClient;
        private readonly IPermissionsRelationsByRoleClient _permissionsRelationsByRoleClient;
        private readonly DefaultPagesByRolesService _defaultPagesByRolesService;

        public UpdateRoleCommand(
            IRolesClient rolesClient,
            IPermissionsRelationsByRoleClient permissionsRelationsByRoleClient,
            DefaultPagesByRolesService defaultPagesByRolesService)
        {
            _rolesClient = rolesClient;
            _permissionsRelationsByRoleClient = permissionsRelationsByRoleClient;
            _defaultPagesByRolesService = defaultPagesByRolesService;
        }

        public async Task ExecuteAsync(Guid roleId, UpdateRoleModel updateRoleModel)
        {
            var name = updateRoleModel.Name;
            var permissionIds = updateRoleModel.Permissions
                .Select(permission => permission.Id)
                .ToArray();
            var defaultPage = updateRoleModel.DefaultPage;

            await _rolesClient.Update(roleId, new RoleClientInfo
            {
                Name = name
            });
                        
            await _permissionsRelationsByRoleClient.SyncPermissionsWithRole(permissionIds, roleId);

            await _defaultPagesByRolesService.SetDefaultPage(roleId, defaultPage);
        }
    }
}
