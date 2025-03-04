using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace MeisterSoft.Vector.The1c.Api
{
    public static class WebHostExtensions
    {
        public static async Task<IWebHost> ResetSynchronizationStatus(this IWebHost webHost)
        {
            if (webHost == null)
                throw new ArgumentNullException(nameof(webHost));

            using (IServiceScope scope = webHost.Services.CreateScope())
            {
                try
                {
                    var resetSynchronizationStatusService =
                        scope.ServiceProvider.GetRequiredService<ResetSynchronizationStatusService>();

                    await resetSynchronizationStatusService.ResetSynchronizationStatus();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error reset synchronization status!");
                    throw;
                }
            }

            return webHost;
        }
    }
}
