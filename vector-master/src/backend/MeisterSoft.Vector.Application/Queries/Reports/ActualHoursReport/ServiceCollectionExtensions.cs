using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddActualHoursReport(this IServiceCollection services)
        {
            services.AddScoped<GetActualHoursReportQuery>();
            services.AddSingleton<ICsvStreamCreator, CsvStreamCreator>();
            services.AddScoped<IUserDateActualTimeSelector, UserDateActualTimeSelector>();
            services.AddScoped<IUsersWithProviderNameSelector, UsersWithProviderNameSelector>();
            services.AddScoped<IRecordsSelector, RecordsSelector>();

            return services;
        }
    }
}
