using MeisterSoft.Common.IntegrationTests;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class SettingsClient : BaseClient
    {
        public SettingsClient(HttpClientFacade client) : base(client, "settings")
        {

        }

        public async Task<Response> SetVat(decimal vat)
        {
            return await Put($"vat", vat);
        }

        public async Task<Response<decimal>> GetVat()
        {
            return await Get<decimal>($"vat");
        }
    }
}
