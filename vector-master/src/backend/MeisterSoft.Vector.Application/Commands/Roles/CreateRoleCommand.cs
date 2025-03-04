using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Permissions;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Roles;
using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Services;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Roles
{
    public sealed class CreateRoleCommand
    {
        private readonly IRolesClient _rolesClient;
        private readonly IPermissionsRelationsByRoleClient _permissionsRelationsByRoleClient;
        private readonly DefaultPagesByRolesService _defaultPagesByRolesService;

        public CreateRoleCommand(
            IRolesClient rolesClient,
            IPermissionsRelationsByRoleClient permissionsRelationsByRoleClient,
            DefaultPagesByRolesService defaultPagesByRolesService)
        {
            _rolesClient = rolesClient;
            _permissionsRelationsByRoleClient = permissionsRelationsByRoleClient;
            _defaultPagesByRolesService = defaultPagesByRolesService;
        }

        public async Task<RoleModel> ExecuteAsync(CreateRoleModel createRoleModel)
        {
            var name = createRoleModel.Name;
            var permissionIds = createRoleModel.Permissions
                .Select(permission => permission.Id)
                .ToArray();
            var defaultPage = createRoleModel.DefaultPage;

            var roleId = await _rolesClient.CreateSystemRole(new RoleClientInfo
            {
                Name = name
            });

            await _permissionsRelationsByRoleClient.SyncPermissionsWithRole(permissionIds, roleId);

            await _defaultPagesByRolesService.SetDefaultPage(roleId, defaultPage);

            return new RoleModel
            {
                Id = roleId,
                Name = name,
                Permissions = createRoleModel.Permissions.ToArray(),
                DefaultPage = defaultPage
            };
        }
    }
}
