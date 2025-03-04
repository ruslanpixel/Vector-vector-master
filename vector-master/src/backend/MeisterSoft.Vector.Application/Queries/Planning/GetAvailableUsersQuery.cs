using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public sealed class GetAvailableUsersQuery
    {
        private readonly WorkingTimeService _workingTimeService;
        private readonly IExistsQuery _existsQuery;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly ITeamsRepository _teamsRepository;
        private readonly IStageMarksRepository _stageMarksRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAvailableUsersQuery(
            WorkingTimeService workingTimeService,
            IExistsQuery existsQuery,
            ICurrentUserStorage currentUserStorage,
            ITeamsRepository teamsRepository,
            IStageMarksRepository stageMarksRepository,
            IGetQueryableQuery getQueryableQuery)
        {
            _workingTimeService = workingTimeService;
            _existsQuery = existsQuery;
            _currentUserStorage = currentUserStorage;
            _teamsRepository = teamsRepository;
            _stageMarksRepository = stageMarksRepository;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TeamWithUsersTimeModel[]> ExecuteAsync(Guid stageMarkId, DatePeriodQueryModel datePeriodQueryModel)
        {
            DateTime from = datePeriodQueryModel.From.Value.Date;
            DateTime to = datePeriodQueryModel.To.Value.Date;

            if (from > to)
                throw new ArgumentException($"{nameof(from)} more than {nameof(to)}");

            if (await _existsQuery.ExecuteAsync<StageMark>(stageMarkId) == false)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var usersByTeams = await _teamsRepository.GetUsersByTeamsContainsUser(currentUser.Id);

            var teamIdsByStageMark = await _stageMarksRepository.GetTeamsByStageMark(stageMarkId);

            usersByTeams = usersByTeams
                .Where(kvp => teamIdsByStageMark.Contains(kvp.Key))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            var userTimeModels = usersByTeams
                .Select(usersByTeam => new TeamWithUsersTimeModel
                {
                    TeamId = usersByTeam.Key,
                    Users = usersByTeam.Value
                        .Select(userId => new UserTimeByTeamModel(userId))
                        .ToArray()
                }).ToArray();

            if (userTimeModels.Length > 0)
            {
                await EnrichTotalPlannedTime(userTimeModels, from, to);

                await EnrichTotalTime(userTimeModels, from, to);
            }

            return userTimeModels;
        }

        private async Task EnrichTotalPlannedTime(TeamWithUsersTimeModel[] teamWithUsersTimeModels, DateTime from, DateTime to)
        {
            var userIds = teamWithUsersTimeModels
                .SelectMany(m => m.Users)
                .Select(u => u.UserId)
                .Distinct()
                .ToArray();

            var teamIds = teamWithUsersTimeModels
                .Select(u => u.TeamId)
                .ToArray();

            var userTaskTimeTuples = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByUsers(userIds)
                .ByTeams(teamIds)
                .ByDates(from, to)
                .Select(utr => new
                {
                    utr.UserTask.TeamId,
                    utr.UserTask.UserId,
                    utr.PlannedMinutes
                })
                .GroupBy(a => new { a.UserId, a.TeamId })
                .Select(a => new
                {
                    a.Key.UserId,
                    a.Key.TeamId,
                    TotalPlannedMinutes = a.Sum(b => b.PlannedMinutes)
                }).ToArrayAsync();

            foreach (var teamWithUsersTimeModel in teamWithUsersTimeModels)
                foreach (var user in teamWithUsersTimeModel.Users)
                {
                    var foundTuple = userTaskTimeTuples
                        .FirstOrDefault(t => t.TeamId == teamWithUsersTimeModel.TeamId && t.UserId == user.UserId);

                    if (foundTuple != null)
                        user.TotalPlannedMinutes = foundTuple.TotalPlannedMinutes;
                }
        }

        private async Task EnrichTotalTime(TeamWithUsersTimeModel[] teamWithUsersTimeModels, DateTime from, DateTime to)
        {
            int totalMinutes = await _workingTimeService.GeTotalWorkingMinutes(from, to);

            foreach (var teamWithUsersTimeModel in teamWithUsersTimeModels)
                foreach (var user in teamWithUsersTimeModel.Users)
                    user.TotalMinutes = totalMinutes;
        }
    }
}
