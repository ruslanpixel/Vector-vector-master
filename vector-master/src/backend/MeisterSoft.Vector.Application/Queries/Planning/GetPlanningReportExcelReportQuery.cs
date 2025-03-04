using ClosedXML.Excel;
using MeisterSoft.Common;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.ExcelReports;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public sealed class GetPlanningReportExcelReportQuery
    {
        private readonly IUsersClient _usersClient;
        private readonly GetPlanningReportLegendQuery _getPlanningReportLegendQuery;
        private readonly GetPlanningReportDataQuery _getPlanningReportDataQuery;

        public GetPlanningReportExcelReportQuery(
            IUsersClient usersClient,
            GetPlanningReportLegendQuery getPlanningReportLegendQuery,
            GetPlanningReportDataQuery getPlanningReportDataQuery)
        {
            _usersClient = usersClient;
            _getPlanningReportLegendQuery = getPlanningReportLegendQuery;
            _getPlanningReportDataQuery = getPlanningReportDataQuery;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel, 
            PlanningReportFilterModel planningReportFilterModel)
        {
            var legend = await _getPlanningReportLegendQuery.ExecuteAsync();
            var dataForLegend = await _getPlanningReportDataQuery.ExecuteAsync(datePeriodQueryModel);

            var headers = new List<string>()
            {
                "Проект",
                "Шифр проекта",
                "Название этапа",
                "Название марки",
                "Название задачи",
                "Статус задачи",
                "Исполнитель",
                "Подразделения",
                "Начало",
                "Окончание"
            };

            var datesRange = (datePeriodQueryModel.From.Value.ToUniversalTime(), 
                datePeriodQueryModel.To.Value.ToUniversalTime())
                .ToRange();

            var datesHeaders = datesRange
                .Select(date => date.ToString("dd.MM"))
                .ToArray();

            var users = await _usersClient.GetShortUserModels();

            var data = new List<object[]>();

            foreach (var legendItem in legend)
            {
                var item = new List<object>
                {
                    legendItem.ProjectName.Value,
                    legendItem.Project.Value,
                    legendItem.Stage.Value,
                    legendItem.StageMark.Value,
                    legendItem.Task.Value,
                    legendItem.UserTaskStatus.Value,
                    users.FirstOrDefault(user=>user.Id ==legendItem.UserId)?.UserName ?? "-", //todo: правильно вычислять userName
                    string.Join(", ", legendItem.Teams.Select(team => team.Value)),
                    legendItem.TaskDateRange.Start,
                    legendItem.TaskDateRange.End
                };

                var dates = dataForLegend.FirstOrDefault(d => d.UserTaskId == legendItem.UserTaskId);
                foreach (var date in datesRange)
                {
                    if (dates != null)
                    {
                        var day = dates.Days.FirstOrDefault(d => d.Date == date);

                        if (day != null)
                        {
                            if (day.ServiceTaskShortName == null)
                                item.Add($"{ToExcelReportTimeSpan(day.PlannedMinutes)}" +
                                    $" / {ToExcelReportTimeSpan(day.ActualMinutes)}");
                            else
                                item.Add(day.ServiceTaskShortName);

                            continue;
                        }
                    }

                    item.Add(null);
                }

                data.Add(item.ToArray());
            }

            headers.AddRange(datesHeaders);

            var stream = Workbook.Create(worksheet =>
            {
                var table = worksheet.Cell(1, 1).InsertTable(data);

                table.Theme = XLTableTheme.TableStyleMedium15;

                for (int i = 0; i < headers.Count; i++)
                    table.HeadersRow().Cell(i + 1).SetValue(headers[i]);

                worksheet.Columns().AdjustToContents(1, 1, XLWorkbookExtensions.MaxColumnWidthInSymbols);
                worksheet.Rows().AdjustToContents(1, XLWorkbookExtensions.MinRowHeightInPixels, 
                    XLWorkbookExtensions.MaxRowHeightInPixels);
            });

            var fileName = $"{FileNames.PlanningReport}.{FileNames.FileExtension}";

            return (fileName, stream);
        }


        public static string ToExcelReportTimeSpan(int minutes)
        {
            var timeSpan = TimeSpan.FromMinutes(minutes);
            if (minutes % 60 == 0)
                return timeSpan.ToString(@"HH");
            else
                return timeSpan.ToString(@"HH\:mm");
        }
    }
}
