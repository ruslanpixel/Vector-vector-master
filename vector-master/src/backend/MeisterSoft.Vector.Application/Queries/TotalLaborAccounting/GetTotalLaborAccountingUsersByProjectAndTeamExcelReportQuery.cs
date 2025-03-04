using ClosedXML.Excel;
using MeisterSoft.Common;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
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
    public sealed class GetTotalLaborAccountingUsersByProjectAndTeamExcelReportQuery
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly ITeamsRepository _teamsRepository;
        private readonly IUsersClient _usersClient;
        private readonly GetTotalLaborAccountingUsersByProjectAndTeamQuery _getTotalLaborAccountingUsersQuery;

        public GetTotalLaborAccountingUsersByProjectAndTeamExcelReportQuery(
            IProjectsRepository projectsRepository,
            ITeamsRepository teamsRepository,
            IUsersClient usersClient,
            GetTotalLaborAccountingUsersByProjectAndTeamQuery getTotalLaborAccountingUsersQuery)
        {
            _projectsRepository = projectsRepository;
            _teamsRepository = teamsRepository;
            _usersClient = usersClient;
            _getTotalLaborAccountingUsersQuery = getTotalLaborAccountingUsersQuery;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid projectId, Guid teamId,
            DatePeriodQueryModel datePeriodQueryModel)
        {
            var inputData = await _getTotalLaborAccountingUsersQuery.ExecuteAsync(
                projectId, teamId, datePeriodQueryModel);

            var projectName = await _projectsRepository.GetProjectName(projectId);
            var teamName = await _teamsRepository.GetTeamName(teamId);
            var users = await _usersClient.GetShortUserModels();

            var data = inputData.Select(a => new object[]
            {
                users.FirstOrDefault(user=> user.Id == a.UserId)?.UserName ?? "-", //todo: правильно вычислять имя пользователя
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
                    { "Подразделение", teamName },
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
                        (UserNameHeader,TotalSummaryHeader),
                        (PlannedManHoursHeader,totalPlannedManHours),
                        (AcceptedActualManHoursHeader,totalAcceptedActualManHours),
                        (NotAcceptedActualManHoursHeader,totalNotAcceptedActualManHours),
                        (PercentageOfCompletionHeader, totalPercentageOfCompletion)
                    },
                    data,
                    positionColum: 2,
                    positionRow: 2);
            });

            var fileName = $"{FileNames.TotalLaborAccounting.UsersByTeamAndProjectFileName}" +
                $".{FileNames.FileExtension}";

            return (fileName, stream);
        }
    }
}
