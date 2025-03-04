using ClosedXML.Excel;
using MeisterSoft.Common;
using MeisterSoft.Vector.Application.ExcelReports;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Application.Queries.TotalLaborAccounting.TotalLaborAccountingStringConsts;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public sealed class GetTotalLaborAccountingTeamsByProjectExcelReportQuery
    {
        private readonly GetTotalLaborAccountingTeamsByProjectQuery _getTotalLaborAccountingTeamsQuery;
        private readonly IProjectsRepository _projectsRepository;

        public GetTotalLaborAccountingTeamsByProjectExcelReportQuery(
            GetTotalLaborAccountingTeamsByProjectQuery getTotalLaborAccountingTeamsQuery,
            IProjectsRepository projectsRepository)
        {
            _getTotalLaborAccountingTeamsQuery = getTotalLaborAccountingTeamsQuery;
            _projectsRepository = projectsRepository;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid projectId,
            DatePeriodQueryModel datePeriodQueryModel)
        {
            var inputData = await _getTotalLaborAccountingTeamsQuery.ExecuteAsync(projectId, datePeriodQueryModel);

            var projectName = await _projectsRepository.GetProjectName(projectId);

            var data = inputData.Select(a => new object[]
            {
                a.TeamName,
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
                            { "Проект", projectName },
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
                        (TeamNameHeader,TotalSummaryHeader),
                        (PlannedManHoursHeader,totalPlannedManHours),
                        (AcceptedActualManHoursHeader, totalAcceptedActualManHours),
                        (NotAcceptedActualManHoursHeader, totalNotAcceptedActualManHours),
                        (PercentageOfCompletionHeader, totalPercentageOfCompletion)
                   },
                   data,
                   positionColum: 2,
                   positionRow: 2);
            });

            var fileName = $"{FileNames.TotalLaborAccounting.TeamsByProjectFileName}.{FileNames.FileExtension}";

            return (fileName, stream);
        }
    }
}
