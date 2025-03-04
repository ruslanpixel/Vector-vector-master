using MeisterSoft.Vector.Application.ExcelReports;
using MeisterSoft.Vector.Application.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using static MeisterSoft.Vector.Application.Queries.TotalLaborAccounting.TotalLaborAccountingStringConsts;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public sealed class GetTotalLaborAccountingProjectsExcelReportQuery
    {
        private readonly GetTotalLaborAccountingProjectsQuery _getTotalLaborAccountingProjectsQuery;

        public GetTotalLaborAccountingProjectsExcelReportQuery(
            GetTotalLaborAccountingProjectsQuery getTotalLaborAccountingProjectsQuery)
        {
            _getTotalLaborAccountingProjectsQuery = getTotalLaborAccountingProjectsQuery;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel,
            bool isOnlyByPeriod)
        {
            var inputData = await _getTotalLaborAccountingProjectsQuery.ExecuteAsync(datePeriodQueryModel,
                isOnlyByPeriod);

            var data = inputData.Select(a => new object[]
            {
                a.ProjectName,
                TimeSpan.FromMinutes(a.TotalPlannedMinutes),
                TimeSpan.FromMinutes(a.TotalAcceptedActualMinutes),
                TimeSpan.FromMinutes(a.TotalNotAcceptedActualMinutes),
                PercentageOfCompletion.Calculate(a.TotalPlannedMinutes, a.TotalAcceptedActualMinutes),
            }).ToArray();

            var stream = Workbook.Create(worksheet =>
            {
                worksheet.AddLegend(
                   new Dictionary<string, object>
                   {
                            { "Начало", datePeriodQueryModel.From.Value },
                            { "Конец", datePeriodQueryModel.To.Value }
                   },
                   positionColum: 7,
                   positionRow: 2);

                var totalPlannedManHours = TimeSpan.FromMinutes(data.Sum(d => ((TimeSpan)d[1]).TotalMinutes));
                var totalAcceptedActualManHours = TimeSpan.FromMinutes(data.Sum(d => ((TimeSpan)d[2]).TotalMinutes));
                var totalNotAcceptedActualManHours = TimeSpan.FromMinutes(data.Sum(d => ((TimeSpan)d[3]).TotalMinutes));
                var totalPercentageOfCompletion =
                    PercentageOfCompletion.Calculate(totalPlannedManHours, totalAcceptedActualManHours);

                worksheet.AddSimpleTable(
                    new (string, object)[]
                    {
                        (ProjectNameHeader,TotalSummaryHeader),
                        (PlannedManHoursHeader,totalPlannedManHours),
                        (AcceptedActualManHoursHeader,totalAcceptedActualManHours),
                        (NotAcceptedActualManHoursHeader,totalNotAcceptedActualManHours),
                        (PercentageOfCompletionHeader, totalPercentageOfCompletion)
                    },
                    data,
                    positionColum: 2,
                    positionRow: 2);
            });

            var fileName = $"{FileNames.TotalLaborAccounting.ProjectsFileName}.{FileNames.FileExtension}";

            return (fileName, stream);
        }
    }
}
