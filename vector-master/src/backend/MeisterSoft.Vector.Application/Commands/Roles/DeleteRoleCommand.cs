using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Exceptions.CustomExceptions.BadRequestExceptions;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Roles
{
    public sealed class DeleteRoleCommand
    {
        private readonly IRolesClient _rolesClient;

        public DeleteRoleCommand(IRolesClient rolesClient)
        {
            _rolesClient = rolesClient;
        }

        public async Task ExecuteAsync(Guid roleId)
        {
            await _rolesClient.Remove(roleId);
        }
    }
}
