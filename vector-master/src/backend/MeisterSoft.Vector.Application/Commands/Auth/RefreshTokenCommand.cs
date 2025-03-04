using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Commands.Auth
{
    public sealed class RefreshTokenCommand
    {
        private readonly JwtSignKeyUtil _jwtSignKeyUtil;
        private readonly IAuthClientFacade _authClientFacade;

        public RefreshTokenCommand(
            JwtSignKeyUtil jwtSignKeyUtil,
            IAuthClientFacade authClientFacade)
        {
            _jwtSignKeyUtil = jwtSignKeyUtil;
            _authClientFacade = authClientFacade;
        }

        public async Task<TokensModel> ExecuteAsync(string refreshToken)
        {
            if (refreshToken == null)
                throw new BadRequestException($"{nameof(refreshToken)} not set");

            TokensModel tokensModel = await _authClientFacade.RefreshTokenAsync(refreshToken);

            await _jwtSignKeyUtil.CheckAndSyncJwtSignKey(tokensModel);

            return tokensModel;
        }
    }
}
