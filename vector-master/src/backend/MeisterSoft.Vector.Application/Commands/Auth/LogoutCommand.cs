using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Domain.Exceptions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Auth
{
    public sealed class LogoutCommand
    {
        private readonly IAuthClientFacade _authClientFacade;

        public LogoutCommand(IAuthClientFacade authClientFacade)
        {
            _authClientFacade = authClientFacade;
        }

        public async Task ExecuteAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new BadRequestException($"{nameof(refreshToken)} not set");

            await _authClientFacade.LogoutAsync(refreshToken);
        }
    }
}
