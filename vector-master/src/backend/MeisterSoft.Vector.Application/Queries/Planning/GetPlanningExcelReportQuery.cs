using ClosedXML.Excel;
using MeisterSoft.Common;
using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.ExcelReports;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Application.TotalLaborAccounting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Application.Queries.TotalLaborAccounting.TotalLaborAccountingStringConsts;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public sealed class GetPlanningExcelReportQuery
    {
        private readonly GetPlanningQuery _getPlanningQuery;

        public const string FileName = "Планирование";

        public const string LegendModeTitle = "Режим времени";
        public const string LegendStartTitle = "Начало";
        public const string LegendEndTitle = "Окончание";

        public const string TableStartHeader = "Начало";
        public const string TableEndHeader = "Окончание";
        public const string TableStatusHeader = "Статус";
        public const string TableDatesHeder = "Дата";

        public const string ProjectSubHeaderColor = "#888888";
        public const string StageSubHeaderColor = "#AAAAAA";
        public const string StageMarkSubHeaderColor = "#CCCCCC";
        public const string UserTaskSubHeaderColor = "#EEEEEE";

        public const int TableHeaderFirstRow = 6;
        public const int TableHeaderFirstColumn = 1;

        public const int TableDataFirstRow = 8;
        public const int LegendFistRow = 2;
        public const int LegendFistColumn = 2;

        public GetPlanningExcelReportQuery(GetPlanningQuery getPlanningQuery)
        {
            _getPlanningQuery = getPlanningQuery;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(PlannedFiltersModel plannedFiltersModel,
            PlanningExcelReportMode mode)
        {
            var from = plannedFiltersModel.Duration.Start.Value.ToUniversalTime().Date;
            var to = plannedFiltersModel.Duration.End.Value.ToUniversalTime().Date;

            var data = await _getPlanningQuery.ExecuteAsync(plannedFiltersModel);

            var stream = Workbook.Create(worksheet =>
            {
                worksheet.AddLegend(
                    new Dictionary<string, object>
                    {
                        [LegendModeTitle] = mode.Translate(),
                        [LegendStartTitle] = from,
                        [LegendEndTitle] = to,
                    },
                    positionColum: LegendFistColumn,
                    positionRow: LegendFistRow);

                var dates = (from, to).ToRange().ToList();

                var tableHeaderRange = worksheet.Range(TableHeaderFirstRow, TableHeaderFirstColumn,
                    TableHeaderFirstRow + 1, TableHeaderFirstColumn + 4 + dates.Count - 1);
                tableHeaderRange.Cell(1, 2).SetValue(TableStartHeader);
                tableHeaderRange.Cell(1, 3).SetValue(TableEndHeader);
                tableHeaderRange.Cell(1, 4).SetValue(TableStatusHeader);
                tableHeaderRange.Cell(1, 5).SetValue(TableDatesHeder);
                for (int i = 0; i < dates.Count; i++)
                    tableHeaderRange.Cell(2, 5 + i).SetValue(dates[i]);
                tableHeaderRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                tableHeaderRange.Style.Fill.BackgroundColor = XLColor.Black;
                tableHeaderRange.Style.Font.SetBold();
                tableHeaderRange.Style.Font.SetFontColor(XLColor.White);
                tableHeaderRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                tableHeaderRange.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                tableHeaderRange.Range(1, 2, 2, 2).Merge(); // Start
                tableHeaderRange.Range(1, 3, 2, 3).Merge(); // End
                tableHeaderRange.Range(1, 4, 2, 4).Merge(); // Status
                tableHeaderRange.Range(1, 5, 1, 5 + dates.Count - 1).Merge(); // Date

                foreach (var project in data.Legend.Projects)
                {
                    WriteProjectLine(worksheet, project);

                    foreach (var stage in project.Stages)
                    {
                        WriteStageLine(worksheet, stage);

                        foreach (var stageMark in stage.StageMarks)
                        {
                            WriteStageMarkLine(worksheet, stageMark);

                            foreach (var userTask in stageMark.UserTasks)
                            {
                                var itemDates = data.Data.Items.FirstOrDefault(item => item.UserTaskId == userTask.UserTaskId)?.Dates;

                                var datesDictionary = dates.ToDictionary(a => a, a => 0);

                                if (itemDates != null)
                                    foreach (var itemDate in itemDates)
                                    {
                                        if (itemDate.Date >= from && itemDate.Date <= to)
                                            switch (mode)
                                            {
                                                case PlanningExcelReportMode.PlannedTime:
                                                    datesDictionary[itemDate.Date] = itemDate.PlannedMinutes;
                                                    break;
                                                case PlanningExcelReportMode.ActualTime:
                                                    datesDictionary[itemDate.Date] = itemDate.ActualMinutes;
                                                    break;
                                            }
                                    }

                                var datesByUserTask = datesDictionary.Select(kvp => kvp.Value).ToArray();

                                WriteUserTaskLine(worksheet, userTask, dates.Count, datesByUserTask);
                            }
                        }
                    }
                }

                var dataRange = worksheet.Range(TableDataFirstRow, 1, TableDataFirstRow + position - 1, 5 + dates.Count - 1);

                dataRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Rows().Cells().Style.Alignment.SetWrapText(true);
            });

            bool isAppliedFilters = plannedFiltersModel.ProjectIds != null ||
                plannedFiltersModel.StageIds != null ||
                plannedFiltersModel.MarkIds != null ||
                plannedFiltersModel.TaskStatuses != null ||
                plannedFiltersModel.UserIds != null;
            var appliedFilters = isAppliedFilters ? " (с применением фильтров)" : string.Empty;
            var fileName = $"{FileNames.Planning}{appliedFilters}.{FileNames.FileExtension}";

            return (fileName, stream);
        }

        private void WriteProjectLine(IXLWorksheet worksheet, PlanningLegendProjectModel project)
        {
            WriteLine(worksheet, project.ProjectName, project.Duration.Start.Value, project.Duration.End.Value,
                mainLineColor: XLColor.FromHtml(ProjectSubHeaderColor));
        }

        private void WriteStageLine(IXLWorksheet worksheet, PlanningLegendStageModel stage)
        {
            WriteLine(worksheet, stage.StageName, stage.Duration.Start.Value, stage.Duration.End.Value,
                mainLineColor: XLColor.FromHtml(StageSubHeaderColor));
        }

        private void WriteStageMarkLine(IXLWorksheet worksheet, PlanningLegendStageMarkModel stageMark)
        {
            WriteLine(worksheet, stageMark.StageMarkName, stageMark.Duration.Start.Value, stageMark.Duration.End.Value,
                status: stageMark.StageMarkStatus.Translate(),
                statusColor: XLColor.FromHtml(stageMark.StageMarkStatus.GetHtmlColor()),
                mainLineColor: XLColor.FromHtml(StageMarkSubHeaderColor));
        }

        private void WriteUserTaskLine(IXLWorksheet worksheet, PlanningLegendUserTaskModel userTask, int datesCount,
            int[] dateMinutes)
        {
            WriteLine(worksheet, userTask.TaskName, userTask.Duration.Start.Value, userTask.Duration.End.Value,
                status: userTask.UserTaskStatus.Translate(),
                statusColor: XLColor.FromHtml(userTask.UserTaskStatus.GetHtmlColor()),
                mainLineColor: XLColor.FromHtml(UserTaskSubHeaderColor),
                dateMinutes: dateMinutes);
        }

        int position = 0;

        private void WriteLine(IXLWorksheet worksheet, string name, DateTime start, DateTime end,
            string status = null, XLColor statusColor = null, XLColor mainLineColor = null,
            int[] dateMinutes = null)
        {
            worksheet.Cell(TableDataFirstRow + position, 1).SetValue(name);
            worksheet.Cell(TableDataFirstRow + position, 2).SetValue(start);
            worksheet.Cell(TableDataFirstRow + position, 3).SetValue(end);

            if (status != null)
            {
                if (statusColor != null)
                    worksheet.Cell(TableDataFirstRow + position, 4).Style.Fill.SetBackgroundColor(statusColor);
                worksheet.Cell(TableDataFirstRow + position, 4).Style.Font.SetFontColor(XLColor.White);
                worksheet.Cell(TableDataFirstRow + position, 4).SetValue(status);
            }

            if (mainLineColor != null)
                worksheet.Cell(TableDataFirstRow + position, 1).Style.Fill.SetBackgroundColor(mainLineColor);

            if (dateMinutes != null)
                for (int i = 0; i < dateMinutes.Length; i++)
                    worksheet.Cell(TableDataFirstRow + position, 5 + i).WriteTime(dateMinutes[i]);

            position++;
        }
    }
}
