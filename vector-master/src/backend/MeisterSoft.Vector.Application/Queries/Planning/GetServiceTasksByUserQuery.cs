using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning.ServiceTasksByUser;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public class GetServiceTasksByUserQuery
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly ITeamsRepository _teamsRepository;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetServiceTasksByUserQuery(
            ICurrentUserStorage currentUserStorage,
            ITeamsRepository teamsRepository,
            IGetQueryableQuery getQueryableQuery)
        {
            _currentUserStorage = currentUserStorage;
            _teamsRepository = teamsRepository;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TimeFundServiceTasksModel> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel)
        {
            var from = datePeriodQueryModel.From.GetValueOrDefault().Date;
            var to = datePeriodQueryModel.To.GetValueOrDefault().Date;

            if (from > to)
                throw new BadRequestException($"{nameof(DatePeriodQueryModel.From)} " +
                    $"is greater than {nameof(DatePeriodQueryModel.To)}");

            //todo: валидировать пользователя

            var currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;
            var userIds = await _teamsRepository.GetMyUserIdsWithMe(currentUserId);

            var records = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByUsers(userIds)
                .ByDates(from, to)
                .ByOnlyServiceTasks()
                .Select(utr => new
                {
                    utr.UserTask.UserId,
                    ServiceTaskId = utr.UserTask.TaskId,
                    utr.Date,
                    utr.PlannedMinutes
                })
                .Where(a => a.PlannedMinutes > 0)
                .ToArrayAsync();

            return new TimeFundServiceTasksModel
            {
                Users = records.GroupBy(record => record.UserId)
                .Select(groupByUser => new TimeFundServiceTasksUserModel
                {
                    UserId = groupByUser.Key,
                    ServiceTasks = groupByUser.GroupBy(groupByUserItem => groupByUserItem.ServiceTaskId)
                    .Select(groupByServiceTask => new TimeFundServiceTaskByUserModel
                    {
                        ServiceTaskId = groupByServiceTask.Key,
                        Dates = groupByServiceTask.Select(groupByServiceTaskItem => new TimeFundServiceTaskByUserDateModel
                        {
                            Date = groupByServiceTaskItem.Date,
                            PlannedMinutes = groupByServiceTaskItem.PlannedMinutes
                        }).ToArray()
                    }).ToArray()
                }).ToArray()
            };
        }
    }
}
