using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.Application.Infrastructure.Services
{
    public interface IAuthClientFacade
    {
        Task<TokensModel> LoginAsync(LoginModel loginViewModel);
        Task<TokensModel> RefreshTokenAsync(string token);
        Task LogoutAsync(string refreshToken);
        Task<IEnumerable<RoleModel>> GetAllRoles(string token);
        Task<Guid> AddRoleAsync(string role, string accessToken);
    }
}
