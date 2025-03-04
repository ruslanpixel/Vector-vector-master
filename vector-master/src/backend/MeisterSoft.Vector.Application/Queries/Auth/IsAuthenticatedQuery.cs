using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Vector.Application.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Auth
{
    public sealed class IsAuthenticatedQuery
    {
        private readonly IAuthenticationClient _authenticationClient;
        private readonly ICurrentUserStorage _currentUserStorage;

        public IsAuthenticatedQuery(
            IAuthenticationClient authenticationClient,
            ICurrentUserStorage currentUserStorage)
        {
            _authenticationClient = authenticationClient;
            _currentUserStorage = currentUserStorage;
        }

        public async Task ExecuteAsync()
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var token = currentUser.Token;

            _authenticationClient.SetJwtToken(token);
            bool isAuthenticated = await _authenticationClient.IsAuthenticated();

            if (!isAuthenticated)
                throw new UnauthorizedException();
        }
    }
}
