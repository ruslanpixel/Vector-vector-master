using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain;
using System;
using System.Linq;
using System.Threading.Tasks;
using TestIt.WebApi.Exceptions;

namespace MeisterSoft.Vector.Application.Commands.Roles
{
    public sealed class AssignRoleToUserCommand
    {
        private readonly IUsersClient _usersClient;
        private readonly GetMaxAllowedNumberOfUsersService _getMaxAllowedNumberOfUsersService;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IRoleRelationsClient _roleRelationsClient;

        public AssignRoleToUserCommand(
            IUsersClient usersClient,
            GetMaxAllowedNumberOfUsersService getMaxAllowedNumberOfUsersService,
            ICurrentUserStorage currentUserStorage,
            IRoleRelationsClient roleRelationsClient)
        {
            _usersClient = usersClient;
            _getMaxAllowedNumberOfUsersService = getMaxAllowedNumberOfUsersService;
            _currentUserStorage = currentUserStorage;
            _roleRelationsClient = roleRelationsClient;
        }

        public async Task ExecuteAsync(Guid roleId, Guid userId)
        {
            var roleNamesCommaSeparated = string.Join(",", VectorRole.AllRoles());
            var numberOfUsers = await _usersClient.CountUsersByRoles(roleNamesCommaSeparated);
            var allowedNumberOfUsers = await _getMaxAllowedNumberOfUsersService.GetMaxAllowedNumberOfUsers(false);
            var isUserIncluded = (await _usersClient.GetUserRoles(userId)).Any();

            if (isUserIncluded == false)
                numberOfUsers++;

            if (numberOfUsers > allowedNumberOfUsers)
                throw new LicenseAttemptToAddExceededAmoutOfUsersException(
                    "License problem: attempt to add exceeded amount of users " +
                    $"(allowedNumberOfUsers:{allowedNumberOfUsers.ToString()})");

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var token = currentUser.Token;

            _roleRelationsClient.SetJwtToken(token);
            await _roleRelationsClient.AddRoleToUser(roleId, userId);
        }
    }
}
