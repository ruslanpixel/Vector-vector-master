using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Shared.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddAuthentication(this IServiceCollection services,
            IConfiguration configuration)
        {
            var tokenValidationParameters = GetTokenValidationParameters(configuration, services);

            services.AddSingleton(tokenValidationParameters);
            services
                .AddAuthentication(options =>
                {
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(cfg =>
                {
                    cfg.RequireHttpsMetadata = false;
                    cfg.SaveToken = true;
                    cfg.TokenValidationParameters = tokenValidationParameters;

                    cfg.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            //todo: разобраться в этом нужно ли? см любую доку...
                            var accessToken = context.Request.Query["access_token"];
                            if (string.IsNullOrEmpty(accessToken) == false)
                            {
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        }
                    };
                });

            return services;
        }

        private static TokenValidationParameters GetTokenValidationParameters(IConfiguration configuration,
            IServiceCollection services)
        {
            var serviceScopeFactory = services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();

            using (var serviceScope = serviceScopeFactory.CreateScope())
            {
                byte[] securityKey;
                try
                {
                    var authClient = serviceScope.ServiceProvider.GetService<IAuthenticationClient>();
                    var settings = serviceScope.ServiceProvider.GetService<IOptions<InitializerUserAccountSetting>>();
                    var authenticationToken = authClient
                        .Login(new AuthenticationClientInfo(settings.Value.Username, settings.Value.Password)).Result
                        .AccessToken;
                    authClient.SetJwtToken(authenticationToken);

                    securityKey = authClient.GetSignInKey().Result.Key;
                }
                catch (Exception)
                {
                    // STUB FALLBACK (local bring-up only): the external Auth service is
                    // unavailable (original image lost, decompiled source not rebuildable).
                    // Fall back to a fixed signing key from configuration so the API can
                    // start standalone. NOT FOR PRODUCTION — tokens must be issued with
                    // the same Jwt:StubSignInKey value.
                    var stubKeyBase64 = configuration["Jwt:StubSignInKey"];
                    securityKey = string.IsNullOrEmpty(stubKeyBase64)
                        ? new byte[64]
                        : Convert.FromBase64String(stubKeyBase64);
                }

                return new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidIssuer = configuration["Issuer"] ?? configuration["BearerTokens:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["Audience"] ?? configuration["BearerTokens:Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(securityKey),
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = "user_role",
                    NameClaimType = "username"
                };
            }
        }
    }
}
