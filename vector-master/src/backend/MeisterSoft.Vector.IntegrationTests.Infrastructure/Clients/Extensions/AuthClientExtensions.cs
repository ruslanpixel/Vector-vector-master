using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class AuthClientExtensions
    {
        public static async Task<Response<TokensModel>> Login(this AuthClient authClient, TestUser user)
        {
            var loginModel = new LoginModel
            {
                Username = user.UserName,
                Password = user.Password
            };

            return await authClient.Login(loginModel);
        }
    }
}
