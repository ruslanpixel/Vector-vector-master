using System.Net.Http;
using System.Threading.Tasks;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class AuthClient : BaseClient
    {
        private const string authorizationHeader = "Authorization";

        public AuthClient(HttpClientFacade client) : base(client, "auth")
        {

        }

        public async Task<Response<TokensModel>> Login(LoginModel model)
        {
            var response = await Post<TokensModel>("login", model);

            _client.AddOrReplaceHeader(authorizationHeader, $"Bearer {response.Value.AccessToken}");

            return response;
        }

        public async Task<Response> Logout(string refreshToken)
        {
            return await Post($"logout?refreshToken={refreshToken}");
        }

        public async Task<Response<TokensModel>> RefreshToken(string refreshToken)
        {
            return await Post<TokensModel>($"refresh-token?refreshToken={refreshToken}");
        }

        public async Task<Response> IsAuthenticated()
        {
            return await Get($"authenticated");
        }

        public async Task<Response<CurrentUserModel>> CurrentUser()
        {
            return await Get<CurrentUserModel>($"current-user");
        }
    }
}
