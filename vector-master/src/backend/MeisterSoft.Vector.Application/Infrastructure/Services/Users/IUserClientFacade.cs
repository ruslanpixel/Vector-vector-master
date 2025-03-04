using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.Application.Infrastructure.Services.Users
{
    public interface IUserClientFacade
    {
        Task<AuthUserModel> GetCurrentAsync(string token);
        Task<AuthUserModel> GetUserByIdAsync(string token, Guid userId);
        Task<IEnumerable<AuthUserModel>> GetUsersByRoleAsync(string token, string role);

        /// <summary>
        /// Получение количества пользователей по ролям
        /// </summary>
        /// <param name="roleNamesCommaSeparated">Список ролей, если Null то получение всех пользователей независимо от роли</param>
        /// <returns>Количество пользователей</returns>
        ValueTask<int> CountUsersByRoles(string roleNamesCommaSeparated);
        Task<IEnumerable<AuthUserModel>> GetAllUsers(string token);
        Task<IEnumerable<AuthUserModel>> GetUsersByIdentifiers(string token, IEnumerable<Guid> identifiers);
    }
}