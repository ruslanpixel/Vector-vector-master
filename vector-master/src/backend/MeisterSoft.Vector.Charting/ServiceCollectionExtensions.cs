using Microsoft.Extensions.DependencyInjection;
using System;

namespace MeisterSoft.Vector.Charting
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCharting(this IServiceCollection services)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            services.AddScoped<IChartPeriodService, ChartPeriodService>();
            services.AddScoped<IChartGroupService, ChartGroupService>();

            return services;
        }
    }
}
