using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Providers;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services.Implementation
{
    public class UsersWithProviderNameSelector : IUsersWithProviderNameSelector
    {
        private readonly IUsersClient _usersClient;
        private readonly IProvidersClient _providersClient;

        public UsersWithProviderNameSelector(IUsersClient usersClient, IProvidersClient providersClient)
        {
            _usersClient = usersClient;
            _providersClient = providersClient;
        }

        public async Task<IEnumerable<UserWithProviderName>> GetUsersWithProviderName()
        {
            var providers = await _providersClient.GetProviders();

            var users = await _usersClient.GetUsers(includeRoles: true);

            return users.Join(providers,
                outerKeySelector: user => user.ProviderId,
                innerKeySelector: provider => provider.Id,
                resultSelector: (user, provider) => new UserWithProviderName
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    //todo: убрать когда будет единый доступ к пользователям
                    DisplayName = user.LastName + " " + user.FirstName,
                    HasRoles = user.Roles.Any(),
                    ProviderName = provider.Name
                }).ToArray();
        }
    }
}
