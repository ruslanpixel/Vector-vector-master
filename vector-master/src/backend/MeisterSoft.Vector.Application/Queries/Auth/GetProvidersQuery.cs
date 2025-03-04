using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Providers;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.Application.Queries.Auth
{
    public sealed class GetProvidersQuery
    {
        private readonly IProvidersClient _providersClient;

        public GetProvidersQuery(IProvidersClient providersClient)
        {
            _providersClient = providersClient;
        }

        public async Task<ProviderModel[]> ExecuteAsync()
        {
            var providerClientModels = await _providersClient.GetProviders();

            return providerClientModels.Select(x => new ProviderModel
            {
                Id = x.Id,
                IsDefault = x.IsDefault,
                Name = x.Name,
                ProviderTypeOption = (ProviderTypeOption)(int)x.ProviderTypeOption
            }).ToArray();
        }
    }
}
