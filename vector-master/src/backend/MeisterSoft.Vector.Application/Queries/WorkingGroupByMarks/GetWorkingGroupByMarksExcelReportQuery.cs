using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Vector.Application.ExcelReports;
using MeisterSoft.Vector.Application.Models.WorkingGroupByMarks.Models;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByMarks.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.WorkingGroupByMarks
{
    public sealed class GetWorkingGroupByMarksExcelReportQuery
    {
        private readonly IUsersClient _usersClient;
        private readonly GetWorkingGroupByMarksQuery _getWorkingGroupByMarksQuery;

        public GetWorkingGroupByMarksExcelReportQuery(
            IUsersClient usersClient,
            GetWorkingGroupByMarksQuery getWorkingGroupByMarksQuery)
        {
            _usersClient = usersClient;
            _getWorkingGroupByMarksQuery = getWorkingGroupByMarksQuery;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid stageId,
            WorkingGroupFilterModel workingGroupFilterModel)
        {
            var inputData = await _getWorkingGroupByMarksQuery.ExecuteAsync(stageId);

            inputData = ApplyFilters(inputData, workingGroupFilterModel);

            var data = new List<object[]>();

            var users = await _usersClient.GetShortUserModels();

            foreach (var inputDataItem in inputData)
            {
                data.Add(new object[]
                {
                    inputDataItem.MarkName,
                    string.Join(", ",inputDataItem.Teams.Select(team=>team.Name)),
                    inputDataItem.DateRange.Start,
                    inputDataItem.DateRange.End,
                    inputDataItem.StageMarkStatus,
                    "Задание"
                });

                foreach (var task in inputDataItem.Tasks)
                {
                    data.Add(new object[]
                    {
                        task.Name,
                        //todo: првильно получать userName
                        string.Join(", ", task.UserIds.Select(userId => users.FirstOrDefault(user=>user.Id == userId)?.UserName ?? "-")),
                        task.DateRange.Start,
                        task.DateRange.End,
                        task.Status,
                        "Задача"
                    });
                }
            }

            var headers = new List<string>
            {
                "Наименование",
                "Подразделение / Исполнитель",
                "Старт",
                "Финиш",
                "Статус",
                "Тип"
            };

            var stream = Workbook.Create(worksheet =>
            {
                var table = worksheet.Cell(1, 1).InsertTable(data);

                for (int i = 0; i < headers.Count; i++)
                    table.HeadersRow().Cell(i + 1).SetValue(headers[i]);

                worksheet.Columns().AdjustToContents(1, 1, XLWorkbookExtensions.MaxColumnWidthInSymbols);
                worksheet.Rows().AdjustToContents(1, XLWorkbookExtensions.MinRowHeightInPixels,
                    XLWorkbookExtensions.MaxRowHeightInPixels);
            });

            var isAppliedFilters = workingGroupFilterModel.TeamIds != null
                || workingGroupFilterModel.StageMarkIds != null;
            var appliedFilters = isAppliedFilters ? " (с применением фильтров)" : string.Empty;
            var fileName = $"{FileNames.WorkingGroupByMarks}{appliedFilters}.{FileNames.FileExtension}";

            return (fileName, stream);
        }

        private WorkingGroupByMarksModel[] ApplyFilters(WorkingGroupByMarksModel[] inputData,
            WorkingGroupFilterModel workingGroupFilterModel)
        {
            IEnumerable<WorkingGroupByMarksModel> query = inputData;

            if (workingGroupFilterModel.StageMarkIds != null)
            {
                query = query.Where(inputDataItem =>
                        workingGroupFilterModel.StageMarkIds.Contains(inputDataItem.StageMarkId));
            }

            if (workingGroupFilterModel.TeamIds != null)
            {
                query = query.Where(inputDataItem => inputDataItem.Teams.Select(team => team.Id)
                        .Intersect(workingGroupFilterModel.TeamIds).Any());
            }

            return query.ToArray();
        }
    }
}
