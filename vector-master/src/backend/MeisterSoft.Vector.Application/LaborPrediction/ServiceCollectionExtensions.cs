using MeisterSoft.Vector.Application.LaborPrediction.Domain;
using MeisterSoft.Vector.Application.LaborPrediction.Domain.Validators;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace MeisterSoft.Vector.Application.LaborPrediction
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddLaborPrediction(this IServiceCollection services)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            services.AddScoped<LaborPredictionDataValidator>();
            services.AddScoped<GetLaborPredictionDataQuery>();
            services.AddScoped<LaborPredictionService>();
            services.AddScoped<PredictCacheService>();

            services.AddSingleton<IFormulaCalculator, FormulaCalculator>();

            services.AddSingleton<MinSamplesCountErrorValidator>();
            services.AddSingleton<SamplesWithEmptyParametersValidator>();

            services.AddSingleton<FormulaCalculateValidator>();
            services.AddSingleton<NotSetFormulaValidator>();
            services.AddSingleton<InvalidCharactersValidator>();
            services.AddSingleton<ContainsNotAllEnabledVariableNamesValidator>();
            services.AddSingleton<ContainsNonexistentVariableNamesValidator>();
            services.AddSingleton<ParseFormulaValidator>();

            services.AddSingleton<IRegressionService, SdcaRegressionService>();

            return services;
        }
    }
}
