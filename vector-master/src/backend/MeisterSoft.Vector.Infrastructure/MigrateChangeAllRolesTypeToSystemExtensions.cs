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
                    // STUB FALLBACK (local bring-up only): this migration calls the external
                    // Auth service, which is unavailable. Skip it so the API can start.
                    // NOT FOR PRODUCTION — must run against a real Auth service.
                    Log.Error(ex, "An error occurred while changing all roles to system - skipping (standalone mode)");
                }
            }

            return webHost;
        }
    }
}
