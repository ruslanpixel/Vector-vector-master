using System;
using LicenseClient;
using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Vector.Shared.Extensions
{
    public static class LicensingExtension
    {
        public static IServiceCollection AddLicensing(this IServiceCollection services,
            string licenseServerUrl)
        {
            Uri licenseServerUri = new Uri(licenseServerUrl);

            services.AddSingleton<ICryptoManager, CryptoManager>();
            services.AddHttpClient<ILicenseServiceClient, LicenseServiceClient>(
                a => a.BaseAddress = licenseServerUri);

            return services;
        }
    }
}
