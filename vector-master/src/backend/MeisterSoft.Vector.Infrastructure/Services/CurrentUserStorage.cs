using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Infrastructure.Helpers;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Extensions;
using System.Linq;

namespace MeisterSoft.Vector.Infrastructure.Services
{
    //todo: перейти на использование _identityUserContainer
    public class CurrentUserStorage : ICurrentUserStorage
    {
        private CurrentUserInfo info;

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserClientFacade _userClientFacade;
        private readonly BearerTokenHelper _bearerTokenHelper;
        private readonly IRolesClient _rolesClient;

        public CurrentUserStorage(
            IHttpContextAccessor httpContextAccessor,
            IUserClientFacade userClientFacade,
            BearerTokenHelper bearerTokenHelper,
            IRolesClient rolesClient)
        {
            _httpContextAccessor = httpContextAccessor;
            _userClientFacade = userClientFacade;
            _bearerTokenHelper = bearerTokenHelper;
            _rolesClient = rolesClient;
            info = null;
        }

        public async Task<CurrentUserInfo> GetCurrentUserAsync()
        {
            if (info != null)
                return info;

            string token = _bearerTokenHelper.Extract(_httpContextAccessor.HttpContext);

            if (MeisterSoft.Vector.Application.StandaloneStubAuth.Enabled && token != null)
                return MeisterSoft.Vector.Application.StandaloneStubAuth.BuildCurrentUserInfo(token);

            if (token == null)
            {
                info = new CurrentUserInfo();
                return info;
            }

            //todo: в текущей версии Auth в currentUser роли не добавляются посли миграции убрать доп вызов
            AuthUserModel authUserModel = await _userClientFacade.GetCurrentAsync(token);

            if (authUserModel != null)
            {
                AuthUserModel user = await _userClientFacade.GetUserByIdAsync(token, authUserModel.Id);

                var rolePermissionsByRoles = await _rolesClient.GetRolesPermissionsByRoles();

                var currentUserRoleNames = user.Roles.Select(role => role.Name).ToArray();

                return new CurrentUserInfo
                {
                    Id = authUserModel.Id,
                    DisplayName = authUserModel.DisplayName,
                    FirstName = authUserModel.FirstName,
                    Email = authUserModel.Email,
                    LastName = authUserModel.LastName,
                    Roles = user.Roles,
                    UserName = authUserModel.UserName,
                    UserType = authUserModel.UserType,
                    Token = token,
                    Permissions = rolePermissionsByRoles
                        .Where(a => currentUserRoleNames.Contains(a.Role.Name))
                        .SelectMany(a => a.Permissions)
                        .Select(p => $"{p.Name}.{p.Type}")
                        .Distinct()
                        .ToArray()
                };
            }

            //Если анонимный метод вдруг вызвал
            return new CurrentUserInfo();
        }
    }
}
