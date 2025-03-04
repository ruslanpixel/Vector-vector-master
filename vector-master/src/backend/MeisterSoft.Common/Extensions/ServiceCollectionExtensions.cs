using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Common.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddScoped<TService1, TService2, TImplementation>(this IServiceCollection services)
            where TImplementation : class, TService1, TService2
            where TService1 : class
            where TService2 : class
        {
            services.AddScoped<TService1, TImplementation>();
            services.AddScoped<TService2, TImplementation>(x => (TImplementation)x.GetService<TService1>());

            return services;
        }
    }
}
