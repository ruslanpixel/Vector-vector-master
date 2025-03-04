using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Roles
{
    public sealed class GetAllRolesQuery
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IAuthClientFacade _authClientFacade;
        private readonly DefaultPagesByRolesService _defaultPagesByRolesService;

        public GetAllRolesQuery(
            ICurrentUserStorage currentUserStorage,
            IAuthClientFacade authClientFacade,
            DefaultPagesByRolesService defaultPagesByRolesService)
        {
            _currentUserStorage = currentUserStorage;
            _authClientFacade = authClientFacade;
            _defaultPagesByRolesService = defaultPagesByRolesService;
        }

        public async Task<RoleModel[]> ExecuteAsync()
        {
            var token = (await _currentUserStorage.GetCurrentUserAsync()).Token;
            var roles = (await _authClientFacade.GetAllRoles(token)).ToArray();

            var defaultPagesByRoles = await _defaultPagesByRolesService.GetDefaultPagesByRoles();

            foreach (var role in roles)
                if (defaultPagesByRoles.TryGetValue(role.Id, out var defaultPage))
                    role.DefaultPage = defaultPage;

            return roles;
        }
    }
}
