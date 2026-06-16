using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Api.Extensions
{
    public static class AuthInitializerExtensions
    {
        public static async Task<IWebHost> InitializeAuth(this IWebHost webHost)
        {
            using (IServiceScope scope = webHost.Services.CreateScope())
            {
                try
                {
                    var authInitializer = scope.ServiceProvider.GetRequiredService<AuthInitializer>();

                    await authInitializer.Initialize();

                }
                catch (Exception ex)
                {
                    // STUB FALLBACK (local bring-up only): the external Auth service is
                    // unavailable, so role/permission seeding is skipped. The API still
                    // starts. NOT FOR PRODUCTION — with a real Auth service this must run.
                    Log.Error(ex, $"An error occurred while initialize in service '{nameof(AuthInitializer)}' - skipping auth seeding (standalone mode)");
                }
            }

            return webHost;
        }
    }
}
