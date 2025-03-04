using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Roles
{
    public sealed class UnassignRoleFromUserCommand
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IRoleRelationsClient _roleRelationsClient;

        public UnassignRoleFromUserCommand(
            ICurrentUserStorage currentUserStorage,
            IRoleRelationsClient roleRelationsClient)
        {
            _currentUserStorage = currentUserStorage;
            _roleRelationsClient = roleRelationsClient;
        }

        public async Task ExecuteAsync(Guid roleId, Guid userId)
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var token = currentUser.Token;

            _roleRelationsClient.SetJwtToken(token);
            await _roleRelationsClient.RemoveRoleFromUser(roleId, userId);
        }
    }
}
