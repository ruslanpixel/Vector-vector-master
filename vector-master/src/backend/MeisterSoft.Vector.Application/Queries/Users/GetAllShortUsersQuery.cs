using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Providers;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Models.Users;

namespace MeisterSoft.Vector.Application.Queries.Users
{
    public class GetAllShortUsersQuery
    {
        private readonly IProvidersClient _providersClient;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IUserClientFacade _userClientFacade;

        public GetAllShortUsersQuery(
            IProvidersClient providersClient,
            ICurrentUserStorage currentUserStorage, IUserClientFacade userClientFacade)
        {
            _providersClient = providersClient;
            _currentUserStorage = currentUserStorage;
            _userClientFacade = userClientFacade;
        }

        public async Task<ShortUserModel[]> ExecuteAsync()
        {
            CurrentUserInfo currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var userModels = await _userClientFacade.GetAllUsers(currentUser.Token);
            var providerClientModels = await _providersClient.GetProviders();

            return userModels
                .OrderBy(u => u.UserName)
                .Select(u =>
                {
                    var result = new ShortUserModel(u);

                    var providerName = providerClientModels
                        .Where(provider => provider.Id == u.ProviderId)
                        .Select(provider => provider.Name)
                        .FirstOrDefault();
                    result.ProviderName = providerName;

                    return result;
                })
                .ToArray();
        }
    }
}