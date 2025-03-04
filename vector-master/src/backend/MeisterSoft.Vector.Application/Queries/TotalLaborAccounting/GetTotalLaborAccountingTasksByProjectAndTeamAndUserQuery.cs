using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public class GetTotalLaborAccountingTasksByProjectAndTeamAndUserQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly ITeamsRepository _teamsRepository;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IProjectsRepository _projectsRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetTotalLaborAccountingTasksByProjectAndTeamAndUserQuery(
            IExistsQuery existsQuery,
            ITeamsRepository teamsRepository,
            ICurrentUserStorage currentUserStorage,
            IProjectsRepository projectsRepository,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _teamsRepository = teamsRepository;
            _currentUserStorage = currentUserStorage;
            _projectsRepository = projectsRepository;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TotalLaborAccountingTaskModel[]> ExecuteAsync(Guid projectId, Guid userId,
            Guid teamId, DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            if (await _existsQuery.ExecuteAsync<Team>(teamId) == false)
                throw new EntityNotFoundException<Team>(teamId);

            //todo: проверять существует ли пользователь

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            if (currentUser.GetTotalLaborAccountingPermissions().HasRead() == false)
            {
                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeams())
                {
                    var userIdsByTeam = await _teamsRepository.GetUserIdsByTeamId(teamId);
                    if (userIdsByTeam.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to this team");
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyProjects())
                {
                    var allowedUserIds = await _projectsRepository.GetAllowedUsersByProject(projectId);
                    if (allowedUserIds.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to this project");
                }

                if (currentUser.GetTotalLaborAccountingPermissions().HasReadOnlyMyTeamsAndProjects())
                {
                    var userIdsByTeam = await _teamsRepository.GetUserIdsByTeamId(teamId);
                    var allowedUserIds = await _projectsRepository.GetAllowedUsersByProject(projectId);

                    if (userIdsByTeam.Contains(currentUser.Id) == false && allowedUserIds.Contains(currentUser.Id) == false)
                        throw new ForbiddenException("You cannot access to this project");
                }
            }

            var tasks = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByProject(projectId)
                .ByDatesWithDefaultDate(from, to)
                .ByOnlyStageMarks()
                .ByUser(userId)
                .ByTeam(teamId)
                // Не показываем задачи в статусе новая если этот человек был снят с неё
                .Where(utr => (utr.UserTask.IsDetached == true && utr.UserTask.Status == UserTaskStatus.New) == false)
                .Select(utr => new
                {
                    utr.UserTask.Status,
                    utr.UserTask.TaskId,
                    TaskName = utr.UserTask.Task.Name,
                    utr.PlannedMinutes,
                    AcceptedActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0,
                    NotAcceptedActualMinutes = utr.Status != TimesheetStatus.Accepted ? utr.ActualMinutes : 0
                }).GroupBy(a => new
                {
                    a.TaskId,
                    a.TaskName,
                    a.Status
                })
                .Select(a => new TotalLaborAccountingTaskModel
                {
                    TaskId = a.Key.TaskId,
                    TaskName = a.Key.TaskName,
                    AggregateStatus = a.Key.Status,
                    TotalPlannedMinutes = a.Sum(x => x.PlannedMinutes),
                    TotalAcceptedActualMinutes = a.Sum(x => x.AcceptedActualMinutes),
                    TotalNotAcceptedActualMinutes = a.Sum(x => x.NotAcceptedActualMinutes),
                })
                .ToArrayAsync();

            return tasks;
        }
    }
}

