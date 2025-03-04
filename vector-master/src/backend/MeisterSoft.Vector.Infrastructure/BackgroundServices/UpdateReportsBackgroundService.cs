using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.BackgroundServices
{
    public class UpdateReportsBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public UpdateReportsBackgroundService(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Log.Information($"{nameof(UpdateReportsBackgroundService)} is starting.");

            stoppingToken.Register(() =>
                Log.Information($"{nameof(UpdateReportsBackgroundService)} background task is stopping."));

            while (!stoppingToken.IsCancellationRequested)
            {
                Log.Information($"{nameof(UpdateReportsBackgroundService)} task doing background work.");

                //todo: сделать так что бы при первой инициализации не кидались warning и
                await UpdatePlanningReportData();
                await UpdatePlanningReport();

                Log.Information($"{nameof(UpdateReportsBackgroundService)} task done background work.");

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken); //todo: вынести в конфиг
            }

            Log.Warning($"{nameof(UpdateReportsBackgroundService)} background task is stopping.");
        }

        private async Task UpdatePlanningReportData()
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                try
                {
                    var _planningReportStorage = scope.ServiceProvider.GetRequiredService<IPlanningReportLegendStorage>();
                    var _planningReportCalculator = scope.ServiceProvider.GetRequiredService<PlanningReportLegendCalculator>();

                    var oldData = _planningReportStorage.GetPlanningReportLegend();

                    if (oldData == null)
                    {
                        Log.Warning($"Method {nameof(IPlanningReportLegendStorage.GetPlanningReportLegend)} of storage " +
                            $"{nameof(IPlanningReportLegendStorage)} suddenly returned null!");
                    }

                    var newData = await _planningReportCalculator.CalculateAsync();

                    _planningReportStorage.SetPlanningReportLegend(newData);

                    string oldDataSerialized = JsonConvert.SerializeObject(oldData);
                    string newDataSerialized = JsonConvert.SerializeObject(newData);

                    if (newDataSerialized != oldDataSerialized)
                        Log.Warning($"{nameof(newDataSerialized)} and {nameof(oldDataSerialized)} not equals!");
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Error in {nameof(UpdateReportsBackgroundService)}!");
                }
            }
        }

        private async Task UpdatePlanningReport()
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                try
                {
                    var _planningReportStorage = scope.ServiceProvider.GetRequiredService<IPlanningReportDataStorage>();
                    var _planningReportCalculator = scope.ServiceProvider.GetRequiredService<PlanningReportDataCalculator>();

                    {
                        var oldData = _planningReportStorage.GetPlanningReportData();

                        if (oldData == null)
                        {
                            Log.Warning($"Method {nameof(IPlanningReportDataStorage.GetPlanningReportData)} of storage " +
                                $"{nameof(IPlanningReportDataStorage)} suddenly returned null!");
                        }

                        var newData = await _planningReportCalculator.CalculateAsync();

                        _planningReportStorage.SetPlanningReportData(newData);

                        string oldDataSerialized = JsonConvert.SerializeObject(oldData);
                        string newDataSerialized = JsonConvert.SerializeObject(newData);

                        if (newDataSerialized != oldDataSerialized)
                            Log.Warning($"{nameof(newDataSerialized)} and {nameof(oldDataSerialized)} not equals!");
                    }

                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Error in {nameof(UpdateReportsBackgroundService)}!");
                }
            }
        }
    }
}
