using System;
using MeisterSoft.Vector.Application.LaborAccounting.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Vector.Application.LaborAccounting
{
    public static class LaborAccountingServiceCollectionExtensions
    {
        public static IServiceCollection AddLaborAccounting(this IServiceCollection services)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            services.AddScoped<GetTaskCardInfoQuery>();
            services.AddScoped<GetTaskCardsQuery>();

            services.AddScoped<FilterValuesApplicator>();
            services.AddScoped<FilterValuesValidator>();
            services.AddScoped<TaskCardModelsSourceService>();
            services.AddScoped<ValidFilterValuesService>();

            services.AddScoped<StageIndexesTreeHelper>();

            return services;
        }
    }
}
