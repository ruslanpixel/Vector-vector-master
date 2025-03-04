using MeisterSoft.Common.Auth.Client.Extensions;
using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Api.Infrastructure.Filters;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Infrastructure;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using MeisterSoft.Vector.Infrastructure.Facades.Users;
using MeisterSoft.Vector.Infrastructure.Helpers;
using MeisterSoft.Vector.Infrastructure.Services;
using MeisterSoft.Vector.Infrastructure.Services.MaxNumberOfUsers;
using MeisterSoft.Vector.Shared;
using MeisterSoft.Vector.Shared.Extensions;
using MeisterSoft.Vector.The1c.Api.Commands;
using MeisterSoft.Vector.The1c.Api.Infrastructure;
using MeisterSoft.Vector.The1c.Api.Queries;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using System.Threading;

namespace MeisterSoft.Vector.The1c.Api
{
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .CreateLogger();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            string defaultConnection = _configuration.GetSection("DB_CONNECTION_STRING").Value;
            services.AddDbContext<DefaultContext>(options => options.UseNpgsql(defaultConnection));

            // Commands
            services.AddScoped<SetTimeSettingsCommand>();
            services.AddScoped<SetZupSettingsCommand>();
            services.AddScoped<SynchronizeCommand>();
            services.AddScoped<TestConnectionCommand>();

            // Queries
            services.AddScoped<GetSynchronizationStatusQuery>();
            services.AddScoped<GetZupSettingsQuery>();
            services.AddScoped<GetTimeSettingsQuery>();

            // Services
            services.AddScoped<SynchronizationStatusService>();
            services.AddScoped<ClockTimeOfSynchronizationService>();
            services.AddScoped<ZupSettingsService>();
            services.AddScoped<ResetSynchronizationStatusService>();

            services.AddScoped<IZupClientFactory, ZupClientFactory>();

            services.AddScoped<The1cSynchronizer>();
            services.AddScoped<Synchronizer>();
            services.AddHostedService<DailySynchronizationHostedService<Synchronizer>>();

            services.AddScoped<ConnectionTester>();

            // Infrastructure
            services.AddScoped<ISettingsService, SettingsService>();
            services.AddScoped<IMaxNumberOfUsersService, MaxNumberOfUsersService>();

            services.AddPagination(_configuration);

            services.AddSwaggerDocumentation();

            var licenseServerUrl = _configuration.GetSection("LICENSING_SERVER_URL").Value;
            services.AddLicensing(licenseServerUrl);

            services.Configure<InitializerUserAccountSetting>(options =>
                _configuration.GetSection("InitializerUserAccount").Bind(options));

            services.AddHttpContextAccessor();
            services.AddScoped(a =>
            {
                var accessor = a.GetService<IHttpContextAccessor>();
                return accessor?.HttpContext == null || accessor.HttpContext.Request?.Method != "GET"
                    ? new CancellationTokenSource()
                    : CancellationTokenSource.CreateLinkedTokenSource(accessor.HttpContext.RequestAborted);
            });

            services.AddSingleton<BearerTokenHelper>();
            services.AddScoped<IUserClientFacade, UserClientFacade>();
            services.AddScoped<ICurrentUserStorage, CurrentUserStorage>();

            string authUrl = _configuration.GetSection("AUTH_URL").Value;
            services.AddAuthClients(authUrl);

            services.AddAuthentication(_configuration.GetSection("BearerTokens"));

            services.AddMvc(config =>
            {
                config.Filters.Add(typeof(LicenseRequiredFilter));
            })
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            app.UseSwaggerDocumentation();

            app.UseGlobalExceptionsMiddleware();

            app.UseAuthentication();

            app.UseMvc();
        }
    }
}
