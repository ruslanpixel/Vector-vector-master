using LicenseClient;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Permissions;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Providers;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Authentication;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Common;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Permission;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.PermissionByRole;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Provider;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.User;
using MeisterSoft.Common.Auth.Client.Abstractions.Options.ProviderClient;
using MeisterSoft.Common.Images.Client;
using MeisterSoft.Vector.Api;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Jwt;
using MeisterSoft.Vector.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HostFiltering;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public static class InMemoryTestServerFactory
    {
        private static readonly Guid localProviderId = Guid.Parse("c40cf2aa-13f7-45ed-9bcf-6726955c5bf8");

        private const string username = "BBb4AgdAZvGG_13_gg12";
        private const string password = "ZAvgar_g11fgd8CD1";

        public static TestServer CreateInMemoryTestServer(TestUserManager users)
        {
            IWebHostBuilder hostBuilder = CreateTestingBuilder(
                GetConfiguredAuthHttpProviderMock(users),
                GetConfiguredAuthenticationClient(users),
                GetConfiguredUsersClient(users),
                GetConfiguredUserServiceForClientMock(users),
                new ImagesClientMock(),
                GetConfiguredProvidersClient(),
                GetConfiguredCryptoManager(),
                GetConfiguredRolesClient(),
                GetConfiguredPermissionsClient());

            return new TestServer(hostBuilder);
        }

        private static IWebHostBuilder CreateTestingBuilder(
            Mock<IAuthClientFacade> authClientFacade,
            Mock<IAuthenticationClient> authenticationClient,
            Mock<IUsersClient> usersClient,
            Mock<IUserClientFacade> userClientFacade,
            IImagesClient imagesClient,
            Mock<IProvidersClient> providersClientMock,
            Mock<ICryptoManager> cryptoManagerMock,
            Mock<IRolesClient> rolesClientMock,
            Mock<IPermissionsClient> permissionsClientMock)
        {
            var configuration = new ConfigurationBuilder()// todo: NO NO NO LOL
                   .SetBasePath(GetVectorPath())
                   .AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: false)
                   .Build();

            return CreateTestingBuilder()
               .UseStartup<Startup>()
               .ConfigureTestServices(s =>
               {
                   s.AddScoped(f => authClientFacade.Object);
                   s.AddScoped(f => authenticationClient.Object);
                   s.AddScoped(f => userClientFacade.Object);
                   s.AddScoped(f => usersClient.Object);
                   s.AddScoped(f => providersClientMock.Object);
                   s.AddScoped(f => rolesClientMock.Object);
                   s.AddScoped(f => permissionsClientMock.Object);
                   s.AddSingleton(f => imagesClient);
                   s.AddScoped(f => cryptoManagerMock.Object);
                   s.AddAuthentication(configuration.GetSection("BearerTokens"));
               })
               .UseConfiguration(configuration)
               .UseEnvironment("Testing");
        }

        private static string GetVectorPath()
        {
            return Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.Parent.ToString(),
                "MeisterSoft.Vector.Api");
        }

        private static IWebHostBuilder CreateTestingBuilder(string[] args = null)
        {
            var builder = new WebHostBuilder();

            if (string.IsNullOrEmpty(builder.GetSetting(WebHostDefaults.ContentRootKey)))
            {
                builder.UseContentRoot(Directory.GetCurrentDirectory());
            }
            if (args != null)
            {
                builder.UseConfiguration(new ConfigurationBuilder().AddCommandLine(args).Build());
            }

            builder.ConfigureAppConfiguration((hostingContext, config) =>
            {
                var env = hostingContext.HostingEnvironment;

                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                      .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: false);

                if (env.IsDevelopment())
                {
                    var appAssembly = Assembly.Load(new AssemblyName(env.ApplicationName));
                    if (appAssembly != null)
                    {
                        config.AddUserSecrets(appAssembly, optional: true);
                    }
                }

                config.AddEnvironmentVariables();

                if (args != null)
                {
                    config.AddCommandLine(args);
                }
            })
            .ConfigureLogging((hostingContext, logging) =>
            {
                logging.AddConfiguration(hostingContext.Configuration.GetSection("Logging"));
                logging.AddConsole();
                logging.AddDebug();
                logging.AddEventSourceLogger();
            }).
            UseDefaultServiceProvider((context, options) =>
            {
                options.ValidateScopes = context.HostingEnvironment.IsDevelopment();
            });

            ConfigureWebDefaults(builder);

            return builder;
        }

        private static void ConfigureWebDefaults(IWebHostBuilder builder)
        {
            builder.UseKestrel((builderContext, options) =>
            {
                options.Configure(builderContext.Configuration.GetSection("Kestrel"));
            })
            .ConfigureServices((hostingContext, services) =>
            {
                // Fallback
                services.PostConfigure<HostFilteringOptions>(options =>
                {
                    if (options.AllowedHosts == null || options.AllowedHosts.Count == 0)
                    {
                        // "AllowedHosts": "localhost;127.0.0.1;[::1]"
                        var hosts = hostingContext.Configuration["AllowedHosts"]?.Split(new[] { ';' },
                            StringSplitOptions.RemoveEmptyEntries);
                        // Fall back to "*" to disable.
                        options.AllowedHosts = (hosts?.Length > 0 ? hosts : new[] { "*" });
                    }
                });
                // Change notification
                services.AddSingleton<IOptionsChangeTokenSource<HostFilteringOptions>>(
                            new ConfigurationChangeTokenSource<HostFilteringOptions>(hostingContext.Configuration));

                services.AddTransient<IStartupFilter, HostFilteringStartupFilter>();
            })
            //.UseIIS()
            .UseIISIntegration();
        }

        private static Mock<ICryptoManager> GetConfiguredCryptoManager()
        {
            Mock<ICryptoManager> mock = new Mock<ICryptoManager>();

            return mock;
        }

        private static Mock<IProvidersClient> GetConfiguredProvidersClient()
        {
            Mock<IProvidersClient> providersClientMock = new Mock<IProvidersClient>();

            providersClientMock
                .Setup(p => p.GetProviders())
                .Returns(Task.FromResult(new List<ProviderClientModel>()
                {
                new ProviderClientModel
                {
                    Id = localProviderId,
                    Name = "local",
                    ProviderTypeOption = ProviderTypeClientOption.Local,
                    IsDefault = true
                }
                }));

            return providersClientMock;
        }

        private static Mock<IAuthenticationClient> GetConfiguredAuthenticationClient(TestUserManager users)
        {
            Mock<IAuthenticationClient> authenticationClientMock = new Mock<IAuthenticationClient>();

            authenticationClientMock
                .Setup(p => p.GetSignInKey())
                .Returns(Task.FromResult(new SymmetricSecurityKeyClientModel
                {
                    Key = TestJwtSecretKeyContainer.Key.Key,
                    KeySize = TestJwtSecretKeyContainer.Key.KeySize
                }));

            authenticationClientMock
                .Setup(p => p.Login(It.Is<AuthenticationClientInfo>(
                    vm => vm.Username == username
                          && vm.Password == password)))
                .Returns(Task.FromResult(new AuthenticationClientModel()
                {
                    AccessToken = "AccessToken",
                    RefreshToken = "RefreshToken"
                }));

            authenticationClientMock
                .Setup(p => p.IsAuthenticated())
                .Returns(Task.FromResult(true));

            authenticationClientMock
            .Setup(p => p.Login(It.Is<AuthenticationClientInfo>(
                vm => users.AllUsers.Any(u => u.UserName == vm.Username && u.Password == vm.Password))))
            .Returns<AuthenticationClientInfo>(loginModel =>
            {
                var user = users.AllUsers
                               .First(u => u.UserName == loginModel.Username && u.Password == loginModel.Password);

                var accessToken = JwtTokenUtil.CreateAccessToken(user);

                user.AccessToken = accessToken;

                return Task.FromResult(new AuthenticationClientModel
                {
                    AccessToken = accessToken,
                    RefreshToken = user.RefreshToken
                });
            });

            return authenticationClientMock;
        }

        private static Mock<IUsersClient> GetConfiguredUsersClient(TestUserManager users)
        {
            var mock = new Mock<IUsersClient>();

            mock.Setup(x => x.GetUserByUserName(It.IsIn(users.AllUsers.Select(u => u.UserName)), It.IsAny<bool>()))
                .Returns((string userName, bool includeRoles) => Task.FromResult(
                    users.AllUsers.First(u => u.UserName == userName).ToUserClientModel()));

            mock.Setup(x => x.GetUsers(It.IsAny<string>(), It.IsAny<PaginationParamsClientModel>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<Guid?>()))
            .Returns((string _1, PaginationParamsClientModel _2, bool _3, bool _4, Guid? _5) => Task.FromResult(
                (IReadOnlyList<UserClientModel>)users.AllUsers.Select(u => u.ToUserClientModel()).ToList()));

            mock.Setup(x => x.GetShortUserModel(It.IsIn(users.AllUsers.Select(u => u.Id))))
              .Returns((Guid userId) => Task.FromResult(
                  users.AllUsers.First(u => u.Id == userId).ToShortUserClientModel()));

            return mock;
        }

        private static Mock<IRolesClient> GetConfiguredRolesClient()
        {
            var mock = new Mock<IRolesClient>();

            var mockModels = new List<RolePermissionByRoleClientModel>();

            foreach (var roleName in VectorRole.AllRoles())
                mockModels.Add(new RolePermissionByRoleClientModel
                {
                    Role = new RoleClientModel
                    {
                        Id = Guid.NewGuid(),
                        IsSystem = false,
                        Name = roleName
                    },
                    Permissions = PredefinedRolePermissions.Role[roleName]
                        .Select(permissionName => new PermissionByRoleClientModel
                        {
                            Id = Guid.NewGuid(),
                            Name = permissionName.Split('.')[0],
                            Type = permissionName.Split('.')[1]
                        })
                        .ToList()
                });

            mock.Setup(s => s.GetRolesPermissionsByRoles()).Returns(Task.FromResult((IEnumerable<RolePermissionByRoleClientModel>)mockModels));

            return mock;
        }

        private static Mock<IPermissionsClient> GetConfiguredPermissionsClient()
        {
            var mock = new Mock<IPermissionsClient>();

            var permissions = new List<string>();

            foreach (var roleName in VectorRole.AllRoles())
                permissions.AddRange(PredefinedRolePermissions.Role[roleName]);

            IReadOnlyList<PermissionClientModel> mockPermissionModels = permissions.Select(permissionName => new PermissionClientModel
            {
                Id = Guid.NewGuid(),
                Name = permissionName.Split('.')[0],
                Type = permissionName.Split('.')[1],
                EntityId = null
            }).ToList();

            mock.Setup(s => s.GetPermissions()).Returns(Task.FromResult(mockPermissionModels));

            return mock;
        }

        private static Mock<IAuthClientFacade> GetConfiguredAuthHttpProviderMock(TestUserManager users)
        {
            Mock<IAuthClientFacade> authHttpProviderMock = new Mock<IAuthClientFacade>();
            Mock<IUserClientFacade> userServiceForClient = new Mock<IUserClientFacade>();

            // Для PermissionInitializer
            authHttpProviderMock
                .Setup(p => p.LoginAsync(It.Is<LoginModel>(
                    vm => vm.Username == username
                          && vm.Password == password)))
                .Returns(Task.FromResult(new TokensModel
                {
                    AccessToken = users.SpecialAdmin.AccessToken,
                    RefreshToken = users.SpecialAdmin.RefreshToken
                }));

            authHttpProviderMock
                .Setup(p => p.LoginAsync(It.Is<LoginModel>(
                    vm => users.AllUsers.Any(u => u.UserName == vm.Username && u.Password == vm.Password))))
                .Returns<LoginModel>(loginModel =>
                {
                    var user = users.AllUsers
                       .First(u => u.UserName == loginModel.Username && u.Password == loginModel.Password);

                    var accessToken = JwtTokenUtil.CreateAccessToken(user);

                    user.AccessToken = accessToken;

                    return Task.FromResult(new TokensModel
                    {
                        AccessToken = accessToken,
                        RefreshToken = user.RefreshToken
                    });
                });

            userServiceForClient
                .Setup(p => p.GetCurrentAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken))))
                .Returns((string accessToken) => Task.FromResult(
                    users.AllUsers.First(u => u.AccessToken == accessToken).ToAuthUserModel()));

            userServiceForClient
                .Setup(p => p.GetCurrentAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken))))
                .Returns((string accessToken) => Task.FromResult(
                    users.AllUsers.First(u => u.AccessToken == accessToken).ToAuthUserModel()));

            userServiceForClient
                .Setup(p => p.GetUserByIdAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken)),
                    It.IsIn(users.AllUsers.Select(u => u.Id))))
                .Returns((string accessToken, Guid userId) => Task.FromResult(
                    users.AllUsers.First(u => u.Id == userId).ToAuthUserModel()));

            userServiceForClient
                .Setup(p => p.GetUserByIdAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken)),
                    It.IsNotIn(users.AllUsers.Select(u => u.Id))))
                .Throws(new NotFoundException());

            userServiceForClient
                .Setup(p => p.GetAllUsers(It.IsIn(users.AllUsers.Select(u => u.AccessToken))))
                .Returns(Task.FromResult(users.AllUsers.Select(u => u.ToAuthUserModel())));

            userServiceForClient
                .Setup(p => p.GetUsersByIdentifiers(
                    It.IsIn(users.AllUsers.Select(u => u.AccessToken)),
                    It.IsAny<IEnumerable<Guid>>()))
                .Returns((string accessToken, IEnumerable<Guid> userIds) => Task.FromResult(
                    users.AllUsers.Where(u => userIds.Contains(u.Id)).Select(u => u.ToAuthUserModel())));

            return authHttpProviderMock;
        }

        private static Mock<IUserClientFacade> GetConfiguredUserServiceForClientMock(TestUserManager users)
        {
            Mock<IUserClientFacade> userServiceForClient = new Mock<IUserClientFacade>();

            userServiceForClient
                .Setup(p => p.GetCurrentAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken))))
                .Returns((string accessToken) => Task.FromResult(
                    users.AllUsers.First(u => u.AccessToken == accessToken).ToAuthUserModel()));

            userServiceForClient
                .Setup(p => p.GetCurrentAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken))))
                .Returns((string accessToken) => Task.FromResult(
                    users.AllUsers.First(u => u.AccessToken == accessToken).ToAuthUserModel()));

            userServiceForClient
                .Setup(p => p.GetUserByIdAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken)),
                    It.IsIn(users.AllUsers.Select(u => u.Id))))
                .Returns((string accessToken, Guid userId) => Task.FromResult(
                    users.AllUsers.First(u => u.Id == userId).ToAuthUserModel()));

            userServiceForClient
                .Setup(p => p.GetUserByIdAsync(It.IsIn(users.AllUsers.Select(u => u.AccessToken)),
                    It.IsNotIn(users.AllUsers.Select(u => u.Id))))
                .Throws(new NotFoundException());

            userServiceForClient
                .Setup(p => p.GetAllUsers(It.IsIn(users.AllUsers.Select(u => u.AccessToken))))
                .Returns(Task.FromResult(users.AllUsers.Select(u => u.ToAuthUserModel())));

            userServiceForClient
                .Setup(p => p.GetUsersByIdentifiers(
                    It.IsIn(users.AllUsers.Select(u => u.AccessToken)),
                    It.IsAny<IEnumerable<Guid>>()))
                .Returns((string accessToken, IEnumerable<Guid> userIds) => Task.FromResult(
                    users.AllUsers.Where(u => userIds.Contains(u.Id)).Select(u => u.ToAuthUserModel())));

            return userServiceForClient;
        }

        internal class HostFilteringStartupFilter : IStartupFilter
        {
            public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
            {
                return app =>
                {
                    app.UseHostFiltering();
                    next(app);
                };
            }
        }
    }
}
