using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Common;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.User;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.Infrastructure.Facades.Users
{
    public class UserClientFacade : IUserClientFacade
    {
        private readonly IUsersClient _usersClient;

        public UserClientFacade(IUsersClient usersClient)
        {
            _usersClient = usersClient;
        }

        public async Task<AuthUserModel> GetCurrentAsync(string token)
        {
            if (token == null)
                throw new ArgumentNullException(nameof(token));

            _usersClient.SetJwtToken(token);
            var currentUser = await _usersClient.GetCurrentUser();

            return Map(currentUser);
        }

        public async Task<AuthUserModel> GetUserByIdAsync(string token, Guid userId)
        {
            if (token == null)
                throw new ArgumentNullException(nameof(token));

            _usersClient.SetJwtToken(token);
            var user = await _usersClient.GetUser(userId, true);

            return Map(user);
        }

        public async Task<IEnumerable<AuthUserModel>> GetUsersByRoleAsync(string token, string role)
        {
            if (token == null)
                throw new ArgumentNullException(nameof(token));

            if (role == null)
                throw new ArgumentNullException(nameof(role));

            _usersClient.SetJwtToken(token);
            var users = await _usersClient.GetUsers(roleNamesCommaSeparated: role);

            return users.Select(Map).ToArray();
        }

        public async ValueTask<int> CountUsersByRoles(string roleNamesCommaSeparated)
        {
            return await _usersClient.CountUsersByRoles(roleNamesCommaSeparated);
        }

        public async Task<IEnumerable<AuthUserModel>> GetAllUsers(string token)
        {
            if (token == null)
                throw new ArgumentNullException(nameof(token));

            _usersClient.SetJwtToken(token);
            var users = await _usersClient.GetUsers(new PaginationParamsClientModel(),
                includeRoles: true);

            return users.Select(Map).ToArray();
        }

        public async Task<IEnumerable<AuthUserModel>> GetUsersByIdentifiers(string token, IEnumerable<Guid> identifiers)
        {
            if (token == null)
                throw new ArgumentNullException(nameof(token));

            _usersClient.SetJwtToken(token);
            var users = await _usersClient.GetUsers(identifiers);

            return users.Select(Map).ToArray();
        }

        private static AuthUserModel Map(UserClientModel user)
        {
            return new AuthUserModel
            {
                Id = user.Id,
                Birthday = user.Birthday,
                Email = user.Email,
                FirstName = user.FirstName,
                IsDisabled = user.IsDisabled,
                LastName = user.LastName,
                MiddleName = user.MiddleName,
                PhoneNumber = user.PhoneNumber,
                UserName = user.UserName,
                UserType = user.UserType,
                ProviderId = user.ProviderId,
                Roles = user.Roles.Select(r => new RoleModel
                {
                    Id = r.Id,
                    Name = r.Name
                }).ToArray()
            };
        }
    }
}