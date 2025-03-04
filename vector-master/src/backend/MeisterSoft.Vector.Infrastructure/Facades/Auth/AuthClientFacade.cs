using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Exceptions;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Authentication;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Roles;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.Infrastructure.Facades.Auth
{
    public sealed class AuthClientFacade : IAuthClientFacade
    {
        private readonly IAuthenticationClient _authenticationClient;
        private readonly IRolesClient _rolesClient;

        public AuthClientFacade(
            IAuthenticationClient authenticationClient,
            IRolesClient rolesClient)
        {
            _authenticationClient = authenticationClient;
            _rolesClient = rolesClient;
        }

        public async Task<TokensModel> LoginAsync(LoginModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                var result = await _authenticationClient.Login(new AuthenticationClientInfo
                {
                    Username = model.Username,
                    Password = model.Password
                });

                return new TokensModel
                {
                    AccessToken = result.AccessToken,
                    RefreshToken = result.RefreshToken
                };
            }
            catch (UnauthorizedException)
            {
                return null;
            }
        }

        public async Task LogoutAsync(string refreshToken)
        {
            if (refreshToken == null)
                throw new ArgumentNullException(nameof(refreshToken));

            await _authenticationClient.Logout(refreshToken);
        }

        public async Task<TokensModel> RefreshTokenAsync(string refreshToken)
        {
            if (refreshToken == null)
                throw new ArgumentNullException(nameof(refreshToken));

            var result = await _authenticationClient.RefreshToken(refreshToken);

            return new TokensModel
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken
            };
        }

        public async Task<Guid> AddRoleAsync(string role, string token)
        {
            _rolesClient.SetJwtToken(token);
            return await _rolesClient.CreateSystemRole(new RoleClientInfo { Name = role });
        }

        public async Task<IEnumerable<RoleModel>> GetAllRoles(string token)
        {
            if (token == null)
                throw new ArgumentNullException(nameof(token));

            _rolesClient.SetJwtToken(token);

            var roles = await _rolesClient.GetRolesPermissionsByRoles();

            return roles.Select(role => new RoleModel
            {
                Id = role.Role.Id,
                Name = role.Role.Name,
                Permissions = role.Permissions
                    .Select(permission => new PermissionModel
                    {
                        Id = permission.Id,
                        Name = permission.Name,
                        Type = permission.Type
                    })
                    .ToArray()
            })
            .ToArray();
        }
    }
}
