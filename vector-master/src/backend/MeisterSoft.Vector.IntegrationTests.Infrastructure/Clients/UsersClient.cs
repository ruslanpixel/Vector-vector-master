using MeisterSoft.Common.IntegrationTests;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models.Users;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class UsersClient : BaseClient
    {
        public UsersClient(HttpClientFacade client) : base(client, "users")
        {

        }

        public async Task<Response<ShortUserModel[]>> GetAllUsers()
        {
            return await Get<ShortUserModel[]>($"");
        }
    }
}
