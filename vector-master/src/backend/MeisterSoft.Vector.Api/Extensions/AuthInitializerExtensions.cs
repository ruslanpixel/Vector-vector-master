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
                    Log.Error(ex, $"An error occurred while initialize in service '{nameof(AuthInitializer)}'");

                    throw;
                }
            }

            return webHost;
        }
    }
}
