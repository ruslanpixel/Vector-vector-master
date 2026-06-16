using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application
{
    public sealed class JwtSignKeyUtil
    {
        private readonly IAuthenticationClient _authenticationClient;
        private readonly TokenValidationParameters _tokenValidationParameters;
        private readonly IOptionsMonitor<JwtBearerOptions> _jwtBearerOptions;
        private readonly InitializerUserAccountSetting _initializerUserAccountSetting;

        public JwtSignKeyUtil(
            IAuthenticationClient authenticationClient,
            TokenValidationParameters tokenValidationParameters,
            IOptionsMonitor<JwtBearerOptions> jwtBearerOptions,
            IOptions<InitializerUserAccountSetting> initializerUserAccountSettingOptions)
        {
            _authenticationClient = authenticationClient;
            _tokenValidationParameters = tokenValidationParameters;
            _jwtBearerOptions = jwtBearerOptions;
            _initializerUserAccountSetting = initializerUserAccountSettingOptions.Value;
        }

        public async Task CheckAndSyncJwtSignKey(TokensModel authenticationClientModel)
        {
            foreach (var validator in _jwtBearerOptions.CurrentValue.SecurityTokenValidators)
            {
                if (validator.CanReadToken(authenticationClientModel.AccessToken))
                {
                    ClaimsPrincipal principal = null;
                    try
                    {
                        principal = validator.ValidateToken(authenticationClientModel.AccessToken,
                            _tokenValidationParameters, out _);
                    }
                    catch (SecurityTokenInvalidSignatureException)
                    {
                        _authenticationClient.SetJwtToken(authenticationClientModel.AccessToken);
                        var key = await _authenticationClient.GetSignInKey();

                        _tokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(key.Key);

                        principal = validator.ValidateToken(authenticationClientModel.AccessToken,
                            _tokenValidationParameters, out _);
                    }

                    if (principal == null)
                        throw new Exceptions.UnauthorizedException();
                }
            }
        }

        // STUB FALLBACK (local bring-up only): self-issue an admin token signed with the
        // API's own validation key when there is no real Auth service to log in against.
        public TokensModel MintStubAdminTokens()
        {
            return StandaloneStubAuth.MintAdminTokens(_tokenValidationParameters);
        }
    }
}
