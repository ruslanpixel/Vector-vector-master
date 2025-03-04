using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Extensions
{
    public static class DatabaseInitializerExtensions
    {
        public static IWebHost MigrateDatabase<TDatabase>(this IWebHost webHost) where TDatabase : DbContext
        {
            using (IServiceScope scope = webHost.Services.CreateScope())
            {
                try
                {
                    using (TDatabase database = scope.ServiceProvider.GetRequiredService<TDatabase>())
                    {
                        database.Database.Migrate();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while migrating the database");
                }
            }

            return webHost;
        }

        public static async Task<IWebHost> InitializeDatabase(this IWebHost webHost)
        {
            using (IServiceScope scope = webHost.Services.CreateScope())
            {
                try
                {
                    await scope.ServiceProvider.GetRequiredService<CalendarSchemeInitializer>().Initialize();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error initializing default schema");
                }
            }

            return webHost;
        }
    }
}
