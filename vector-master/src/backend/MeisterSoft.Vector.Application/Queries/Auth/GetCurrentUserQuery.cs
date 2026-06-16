using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Services;

namespace MeisterSoft.Vector.Application.Queries.Auth
{
    public sealed class GetCurrentUserQuery
    {
        private readonly DefaultPagesByRolesService _defaultPagesByRolesService;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IUserClientFacade _userClientFacade;
        private readonly IRolesClient _rolesClient;

        public GetCurrentUserQuery(
            DefaultPagesByRolesService defaultPagesByRolesService,
            ICurrentUserStorage currentUserStorage,
            IUserClientFacade userClientFacade,
            IRolesClient rolesClient)
        {
            _defaultPagesByRolesService = defaultPagesByRolesService;
            _currentUserStorage = currentUserStorage;
            _userClientFacade = userClientFacade;
            _rolesClient = rolesClient;
        }

        public async Task<CurrentUserModel> ExecuteAsync()
        {
            if (StandaloneStubAuth.Enabled)
                return MeisterSoft.Vector.Application.StandaloneStubAuth.BuildCurrentUserModel();

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var authViewModel = await _userClientFacade.GetCurrentAsync(currentUser.Token);

            var rolePermissionsByRoles = await _rolesClient.GetRolesPermissionsByRoles();

            var currentUserRoles = authViewModel.Roles
                .Select(role => role.Name)
                .ToArray();

            var roles = rolePermissionsByRoles
                .Where(rolePermissionsByRole => currentUserRoles.Contains(rolePermissionsByRole.Role.Name))
                .Select(rolePermissionsByRole => new RoleModel
                {
                    Id = rolePermissionsByRole.Role.Id,
                    Name = rolePermissionsByRole.Role.Name,
                    Permissions = rolePermissionsByRole.Permissions.Select(permission => new PermissionModel
                    {
                        Id = permission.Id,
                        Name = permission.Name,
                        Type = permission.Type
                    }).ToArray()
                }).ToArray();

            var defaultPagesByRoles = await _defaultPagesByRolesService.GetDefaultPagesByRoles();

            foreach (var role in roles)
                if (defaultPagesByRoles.TryGetValue(role.Id, out var defaultPage))
                    role.DefaultPage = defaultPage;

            var currentUserViewModel = new CurrentUserModel
            {
                Id = authViewModel.Id,
                DisplayName = (string.IsNullOrWhiteSpace(authViewModel.DisplayName)) ? null : authViewModel.DisplayName,
                UserName = authViewModel.UserName,
                Email = authViewModel.Email,
                Roles = roles
            };

            return currentUserViewModel;
        }
    }
}