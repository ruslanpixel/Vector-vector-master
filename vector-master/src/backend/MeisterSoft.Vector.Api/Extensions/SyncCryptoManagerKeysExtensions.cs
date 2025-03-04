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
                var installationInfo = await serviceProvider.GetRequiredService<ILicenseServiceClient>()
                    .GetInstallationInfo();
                serviceProvider.GetRequiredService<ICryptoManager>()
                    .Initialize(installationInfo.Verification, installationInfo.Init);

                return webHost;
            }
        }
    }
}