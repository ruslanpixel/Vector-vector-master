using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Services;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public class GetPlanningReportDataQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly PlanningReportDataCalculator _planningReportDataCalculator;
        private readonly IPlanningReportDataStorage _planningReportDataStorage;

        public GetPlanningReportDataQuery(IGetQueryableQuery getQueryableQuery,
            PlanningReportDataCalculator planningReportDataCalculator,
            IPlanningReportDataStorage planningReportDataStorage)
        {
            _getQueryableQuery = getQueryableQuery;
            _planningReportDataCalculator = planningReportDataCalculator;
            _planningReportDataStorage = planningReportDataStorage;
        }

        public async Task<PlanningReportDataModel[]> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel)
        {
            var from = datePeriodQueryModel.From.GetValueOrDefault();
            var to = datePeriodQueryModel.To.GetValueOrDefault();

            if (from > to)
                throw new BadRequestException($"{nameof(DatePeriodQueryModel.From)} " +
                    $"is greater than {nameof(DatePeriodQueryModel.To)}");

            var data = _planningReportDataStorage.GetPlanningReportData();

            if (data == null)
            {
                Log.Warning($"Method {nameof(IPlanningReportDataStorage.GetPlanningReportData)} of storage " +
                    $"{nameof(IPlanningReportDataStorage)} suddenly returned null!");

                data = await _planningReportDataCalculator.CalculateAsync();

                _planningReportDataStorage.SetPlanningReportData(data);
            }

            return SelectByDatePeriod(data, from, to);
        }

        //todo: возможно надо из кеша получать по периоду
        private PlanningReportDataModel[] SelectByDatePeriod(PlanningReportDataModel[] data, DateTime from, DateTime to)
        {
            var results = new List<PlanningReportDataModel>();

            foreach (var item in data)
            {
                var days = item.Days
                        .Where(day => day.Date >= from && day.Date <= to)
                        .ToArray();

                if (days.Any())
                {
                    var clonnedPlanningReportModel = new PlanningReportDataModel(
                        userTaskId: item.UserTaskId,
                        taskId: item.TaskId,
                        userId: item.UserId,
                        days: days);

                    results.Add(clonnedPlanningReportModel);
                }
            }

            return results.ToArray();
        }
    }
}
