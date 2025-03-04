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
    public sealed class GetTasksByProjectAndTeamAndUserExcelReportQuery
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly ITeamsRepository _teamsRepository;
        private readonly IUsersClient _usersClient;
        private readonly GetTotalLaborAccountingTasksByProjectAndTeamAndUserQuery _getTotalLaborAccountingTasksQuery;

        public GetTasksByProjectAndTeamAndUserExcelReportQuery(
            IProjectsRepository projectsRepository,
            ITeamsRepository teamsRepository,
            IUsersClient usersClient,
            GetTotalLaborAccountingTasksByProjectAndTeamAndUserQuery getTotalLaborAccountingTasksQuery)
        {
            _projectsRepository = projectsRepository;
            _teamsRepository = teamsRepository;
            _usersClient = usersClient;
            _getTotalLaborAccountingTasksQuery = getTotalLaborAccountingTasksQuery;
        }

        public async Task<(string fileName, Stream stream)> ExecuteAsync(
            Guid projectId, Guid userId, Guid teamId, DatePeriodQueryModel datePeriodQueryModel)
        {
            var inputData = await _getTotalLaborAccountingTasksQuery.ExecuteAsync(projectId, userId, teamId,
                datePeriodQueryModel);

            var projectName = await _projectsRepository.GetProjectName(projectId);
            var teamName = await _teamsRepository.GetTeamName(teamId);

            var userName = (await _usersClient.GetUser(userId, includeRoles: false)).UserName; //todo: правильно вычислять имя пользователя

            var data = inputData.Select(a => new object[]
            {
                a.TaskName,
                a.AggregateStatus.Translate(),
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
                        { "Пользователь", userName },
                        { "Начало", datePeriodQueryModel.From.Value },
                        { "Конец", datePeriodQueryModel.To.Value }
                    },
                    positionColum: 8,
                    positionRow: 2);

                var totalPlannedManHours = TimeSpan.FromMinutes(data.Sum(d => ((TimeSpan)d[2]).TotalMinutes));
                var totalAcceptedActualManHours = TimeSpan.FromMinutes(data.Sum(d => ((TimeSpan)d[3]).TotalMinutes));
                var totalNotAcceptedActualManHours = TimeSpan.FromMinutes(data.Sum(d => ((TimeSpan)d[4]).TotalMinutes));
                var totalPercentageOfCompletion =
                    PercentageOfCompletion.Calculate(totalPlannedManHours, totalAcceptedActualManHours);

                worksheet.AddSimpleTable(
                    new (string, object)[]
                    {
                        (TaskNameHeader, TotalSummaryHeader),
                        (TaskStatusHeader, null),
                        (PlannedManHoursHeader, totalPlannedManHours),
                        (AcceptedActualManHoursHeader, totalAcceptedActualManHours),
                        (NotAcceptedActualManHoursHeader, totalNotAcceptedActualManHours),
                        (PercentageOfCompletionHeader, totalPercentageOfCompletion)
                    },
                    data,
                    positionColum: 2,
                    positionRow: 2);
            });

            var fileName = $"{FileNames.TotalLaborAccounting.TeamsByUserAndTeamAndProjectFileName}" +
                $".{FileNames.FileExtension}";

            return (fileName, stream);
        }
    }
}
