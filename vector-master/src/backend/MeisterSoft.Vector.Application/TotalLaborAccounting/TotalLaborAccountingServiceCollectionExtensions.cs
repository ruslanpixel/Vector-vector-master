using MeisterSoft.Vector.Application.TotalLaborAccounting.Queries;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace MeisterSoft.Vector.Application.TotalLaborAccounting
{
    public static class TotalLaborAccountingServiceCollectionExtensions
    {
        public static IServiceCollection AddTotalLaborAccounting(this IServiceCollection services)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            services.AddScoped<GetTasksByProjectAndTeamAndUserExcelReportQuery>();

            services.AddScoped<GetTeamsQuery>();
            services.AddScoped<GetTeamsExcelReportQuery>();

            services.AddScoped<GetUsersByTeamQuery>();
            services.AddScoped<GetUsersByTeamExcelReportQuery>();
            services.AddScoped<GetByTeamChartQuery>();

            services.AddScoped<GetProjectsByTeamAndUserQuery>();
            services.AddScoped<GetProjectsByTeamAndUserExcelReportQuery>();

            return services;
        }
    }
}
