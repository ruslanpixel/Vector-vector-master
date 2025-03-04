using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using MeisterSoft.Vector.Infrastructure;
using MeisterSoft.Vector.Api.Filters;
using AutoMapper;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http.Features;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Common.Transactions;
using MeisterSoft.Vector.Api.Extensions;
using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Api.Hubs;
using Microsoft.AspNetCore.Http.Connections;
using MeisterSoft.Vector.Infrastructure.Queue;
using System;
using MeisterSoft.Common.Images.Client;
using MeisterSoft.Vector.Infrastructure.Minio;
using Microsoft.AspNetCore.Http;
using System.Threading;
using MeisterSoft.Vector.Api.Infrastructure.Filters;
using Microsoft.AspNetCore.Authorization;
using MeisterSoft.Vector.Shared.Extensions;
using MeisterSoft.Vector.Shared;

namespace MeisterSoft.Vector.Api
{
    public class Startup
    {
        private readonly IConfiguration _configuration;
        private readonly IHostingEnvironment _env;

        public Startup(IConfiguration configuration, IHostingEnvironment env)
        {
            _configuration = configuration;
            _env = env;

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .CreateLogger();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            if (_env.IsEnvironment("Testing"))
            {
                services.AddDbContext<DefaultContext>(options => options.UseInMemoryDatabase("testvectordb"));
            }
            else
            {
                string defaultConnection = _configuration.GetSection("DB_CONNECTION_STRING").Value;
                services.AddDbContext<DefaultContext>(options => options.UseNpgsql(defaultConnection));
            }

            //---Options-----------------------------------------------------------------------------------------------

            services.Configure<FormOptions>(options =>
            {
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = int.MaxValue;
            });

            services.Configure<CalendarSchemeModel>(options =>
                _configuration.GetSection("DefaultCalendarScheme").Bind(options));

            services.Configure<InitializerUserAccountSetting>(options =>
                _configuration.GetSection("InitializerUserAccount").Bind(options));

            services.AddCustomServices();

            //todo: сделать фабрику для TransactionFilter
            services.AddScoped<DbContext, DefaultContext>();

            services.AddCqrs();

            services.AddAntiforgery(x => x.HeaderName = "X-XSRF-TOKEN");

            services.AddSwaggerDocumentation();

            services.AddCors();

            services.AddHttpContextAccessor();

            services.AddMemoryCache();

            if (!_env.IsEnvironment("Testing")) //todo: убрать когда будет переход с InMemory на SQLite-InMemory
            {
                var licenseServerUrl = _configuration.GetSection("LICENSING_SERVER_URL").Value;
                services.AddLicensing(licenseServerUrl);
            }

            services.AddAutoMapper();

            services.AddPagination(_configuration);

            services.AddSignalR();

            services.AddQueue();

            services.AddDomainEvents();

            if (_env.IsEnvironment("Testing") == false)
            {
                string imagesHost = GetImageHost();
                services.AddImagesClient(imagesHost);
            }

            services.AddMinioClient(_env);

            services.AddScoped(a =>
            {
                var accessor = a.GetService<IHttpContextAccessor>();
                return accessor?.HttpContext == null || accessor.HttpContext.Request?.Method != "GET"
                    ? new CancellationTokenSource()
                    : CancellationTokenSource.CreateLinkedTokenSource(accessor.HttpContext.RequestAborted);
            });

            if (_env.IsEnvironment("Testing") == false)
            {
                string authUrl = _configuration.GetSection("AUTH_URL").Value;
                services.AddAuthClients(authUrl);
                
                services.AddAuthentication(_configuration.GetSection("BearerTokens"));
            }

            services.AddScoped<JwtSignKeyUtil>();

            //---Web Host Initializers---------------------------------------------------------------------------------

            services.AddScoped<CalendarSchemeInitializer>();
            services.AddTransient<DocumentsToMinioMigrator>();
            services.AddTransient<TeamIdsOnUserTasksMigrator>();
            services.AddTransient<ChangeAllRolesTypeToSystemMigrator>();
            services.AddTransient<AuthInitializer>();

            services.AddMvc(config =>
                {
                    //todo: зачем? используется?
                    var policy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
                    config.Filters.Add(new AuthorizeFilter());

                    config.Filters.Add<CustomAuthorizeFilter>();


                    if (!_env.IsEnvironment("Testing")) //todo: убрать когда будет переход с InMemory на SQLite-InMemory
                        config.Filters.Add(typeof(LicenseRequiredFilter));

                    config.Filters.Add(typeof(GlobalExceptionFilter));

                    config.Filters.Add<DomainEventsPublisherFilter>();

                    if (!_env.IsEnvironment("Testing")) //todo: убрать когда будет переход с InMemory на SQLite-InMemory
                        config.Filters.Add(typeof(TransactionFilter<DefaultContext>));

                    config.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

                    config.Filters.AddPaginationFilters();

                    //todo: temp 
                    //if (env.IsDevelopment())
                    {
                        //Отключение защиты от кросс-сайтовых запросов (свагер об это ломается)
                        config.Filters.Add(new IgnoreAntiforgeryTokenAttribute());
                    }
                })
                .AddJsonOptions(options =>
                {
                    options.SerializerSettings.DateFormatString = "yyy-MM-ddTHH:mm:ss.FFFZ";
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                })
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddHealthChecks();
        }

        //todo: вынести в тесты
        private string GetImageHost()
        {
            if (_env.IsEnvironment("Testing"))
                return string.Empty;

            return Environment.GetEnvironmentVariable("IMAGES_HOST");
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            app.UseCors(builder =>
            {
                builder.AllowAnyOrigin();
                builder.AllowAnyMethod();
                builder.AllowAnyHeader();
                builder.AllowCredentials();
                builder.WithOrigins("http://localhost:4200");
            });

            app.UseSwaggerDocumentation();

            app.UseAuthentication();

            app.UseSignalR(routes =>
            {
                routes.MapHub<ProjectsHub>("/api/hubs/projects", o => o.Transports = HttpTransportType.LongPolling);
                routes.MapHub<StagesHub>("/api/hubs/stages", o => o.Transports = HttpTransportType.LongPolling);
            });

            app.UseMvc();

            app.UseHealthChecks("/health");
        }
    }
}
