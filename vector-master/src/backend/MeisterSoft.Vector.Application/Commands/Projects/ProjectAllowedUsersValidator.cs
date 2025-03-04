using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Projects
{
    public sealed class ProjectAllowedUsersValidator
    {
        public ProjectAllowedUsersValidator()
        {

        }

        public async Task ValidateAllowedUsers(Guid[] allowedUserIds)
        {
            //todo: все уникальные
            //todo: все пользователи существуют
            //todo: все пользователи имеют право

            await Task.CompletedTask;
        }
    }
}
