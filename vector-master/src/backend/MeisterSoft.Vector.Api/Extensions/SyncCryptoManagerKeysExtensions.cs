using System;
using System.Threading.Tasks;
using LicenseClient;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Vector.Api.Extensions
{
    public static class SyncCryptoManagerKeysExtensions
    {
        public static async Task<IWebHost> SyncCryptoManagerKeys(this IWebHost webHost)
        {
            using (IServiceScope serviceScope = webHost.Services.CreateScope())
            {
                IServiceProvider serviceProvider = serviceScope.ServiceProvider;
                try
                {
                    var installationInfo = await serviceProvider.GetRequiredService<ILicenseServiceClient>()
                        .GetInstallationInfo();
                    serviceProvider.GetRequiredService<ICryptoManager>()
                        .Initialize(installationInfo.Verification, installationInfo.Init);
                }
                catch (Exception ex)
                {
                    // STUB FALLBACK (local bring-up only): the external License service is
                    // unavailable, so the CryptoManager is left uninitialized and the API
                    // still starts. NOT FOR PRODUCTION — crypto-dependent features need it.
                    Serilog.Log.Error(ex, "SyncCryptoManagerKeys skipped - License service unavailable (standalone mode)");
                }

                return webHost;
            }
        }
    }
}