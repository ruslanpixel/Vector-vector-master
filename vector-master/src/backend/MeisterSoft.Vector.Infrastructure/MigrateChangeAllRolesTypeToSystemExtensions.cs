using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public static class MigrateChangeAllRolesTypeToSystemExtensions
    {
        public static async Task<IWebHost> MigrateChangeAllRolesTypeToSystem(this IWebHost webHost)
        {
            using (IServiceScope scope = webHost.Services.CreateScope())
            {
                try
                {
                    var migrator = scope.ServiceProvider.GetRequiredService<ChangeAllRolesTypeToSystemMigrator>();

                    await migrator.MigrateAsync();

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while changing all roles to system");

                    throw;
                }
            }

            return webHost;
        }
    }
}
