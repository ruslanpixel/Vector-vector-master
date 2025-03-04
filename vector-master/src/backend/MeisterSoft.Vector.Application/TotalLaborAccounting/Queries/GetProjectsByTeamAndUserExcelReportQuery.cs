using MeisterSoft.Common;
using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Vector.Application.ExcelReports;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static MeisterSoft.Vector.Application.Queries.TotalLaborAccounting.TotalLaborAccountingStringConsts;

namespace MeisterSoft.Vector.Application.TotalLaborAccounting.Queries
{
    public sealed class GetProjectsByTeamAndUserExcelReportQuery
    {
        private readonly ITeamsRepository _teamsRepository;
        private readonly IUsersClient _usersClient;
        private readonly GetProjectsByTeamAndUserQuery _getProjectsByTeamAndUserQuery;

        public GetProjectsByTeamAndUserExcelReportQuery(
            ITeamsRepository teamsRepository,
            IUsersClient usersClient,
            GetProjectsByTeamAndUserQuery getProjectsByTeamAndUserQuery)
        {
            _teamsRepository = teamsRepository;
            _usersClient = usersClient;
            _getProjectsByTeamAndUserQuery = getProjectsByTeamAndUserQuery;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(Guid teamId, Guid userId,
            DatePeriodQueryModel datePeriodQueryModel)
        {
            var inputData = await _getProjectsByTeamAndUserQuery.ExecuteAsync(teamId, userId,
               datePeriodQueryModel);

            var teamName = await _teamsRepository.GetTeamName(teamId);

            var userName = (await _usersClient.GetUser(userId, includeRoles: false)).UserName; //todo: правильно вычислять имя пользователя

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
                        { "Подразделение", teamName },
                        { "Пользователь", userName },
                        { "Начало", datePeriodQueryModel.From.Value },
                        { "Конец", datePeriodQueryModel.To.Value }
                    },
                    positionColum: 8,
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

            var fileName = $"{FileNames.TotalLaborAccounting.ProjectsByTeamAndUser}" +
                $".{FileNames.FileExtension}";

            return (fileName, stream);
        }
    }
}
