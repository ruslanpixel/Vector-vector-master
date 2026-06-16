using MeisterSoft.Vector.Application.Exceptions;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Shared;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using System;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Authentication;

namespace MeisterSoft.Vector.Application.Commands.Auth
{
    public class LoginCommand
    {
        private readonly IUserClientFacade _userClientFacade;
        private readonly InitializerUserAccountSetting _initializerUserAccountSetting;
        private readonly JwtSignKeyUtil _jwtSignKeyUtil;
        private readonly IAuthenticationClient _authenticationClient;

        public LoginCommand(
            IOptions<InitializerUserAccountSetting> initializerUserAccountSettingOptions,
            IUserClientFacade userClientFacade,
            JwtSignKeyUtil jwtSignKeyUtil,
            IAuthenticationClient authenticationClient)
        {
            _userClientFacade = userClientFacade;
            _initializerUserAccountSetting = initializerUserAccountSettingOptions.Value;
            _jwtSignKeyUtil = jwtSignKeyUtil;
            _authenticationClient = authenticationClient;
        }

        public async Task<TokensModel> ExecuteAsync(LoginModel loginModel)
        {
            if (StandaloneStubAuth.Enabled)
                return _jwtSignKeyUtil.MintStubAdminTokens();

            string userName = loginModel.Username;
            string password = loginModel.Password;
            Guid? providerId = loginModel.ProviderId;

            if (userName == _initializerUserAccountSetting.Username)
                throw new UnauthorizedException();

            var authenticationClientModel = await _authenticationClient.Login(new AuthenticationClientInfo
            {
                Username = userName,
                Password = password,
                ProviderId = providerId
            });

            if (authenticationClientModel == null)
                throw new UnauthorizedException();

            var user = await _userClientFacade.GetCurrentAsync(authenticationClientModel.AccessToken);

            var roles = user.Roles
                .Select(r => r.Name)
                .ToArray();

            if (roles.Any() == false)
                throw new ForbiddenException();

            var tokensViewModel = new TokensModel
            {
                AccessToken = authenticationClientModel.AccessToken,
                RefreshToken = authenticationClientModel.RefreshToken
            };

            await _jwtSignKeyUtil.CheckAndSyncJwtSignKey(tokensViewModel);

            return tokensViewModel;
        }
    }
}
