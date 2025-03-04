using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Models;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetTotalEmployeeHoursQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetUserByIdQuery _getUserByIdQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetTotalEmployeeHoursQuery(
            IExistsQuery existsQuery,
            AccessToProjectChecker accessToProjectChecker,
            IGetUserByIdQuery getUserByIdQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _accessToProjectChecker = accessToProjectChecker;
            _getUserByIdQuery = getUserByIdQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TotalEmployeeHoursModel[]> ExecuteAsync(Guid projectId)
        {
            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            var groupedUserIdsByStageTasks = await _getQueryableQuery.Execute<UserTaskRelation>()
                .Where(utr => utr.UserTask.Task.StageId != null) //todo: to expression
                .Where(utr => utr.UserTask.Task.Stage.ProjectId == projectId)
                .Select(utr => new { utr.UserTask.UserId, utr.PlannedMinutes, utr.ActualMinutes })
                .GroupBy(a => a.UserId)
                .Select(g => new GroupedUserIdHoursDto
                {
                    UserId = g.Key,
                    TotalPlannedMinutes = g.Sum(item => item.PlannedMinutes),
                    TotalActualMinutes = g.Sum(item => item.ActualMinutes)
                })
                .ToArrayAsync();

            var groupedUserIdsByMarkTasks = await _getQueryableQuery.Execute<UserTaskRelation>()
                .Where(utr => utr.UserTask.Task.StageMarkId != null) //todo: to expression
                .Where(utr => utr.UserTask.Task.StageMark.Stage.ProjectId == projectId)
                .Select(utr => new { utr.UserTask.UserId, utr.PlannedMinutes, utr.ActualMinutes })
                .GroupBy(a => a.UserId)
                .Select(g => new GroupedUserIdHoursDto
                {
                    UserId = g.Key,
                    TotalPlannedMinutes = g.Sum(item => item.PlannedMinutes),
                    TotalActualMinutes = g.Sum(item => item.ActualMinutes)
                })
                .ToArrayAsync();

            IList<TotalEmployeeHoursModel> results = new List<TotalEmployeeHoursModel>();

            var stageTasksUserIds = groupedUserIdsByStageTasks.Select(g => g.UserId).Distinct().ToArray();
            var markTasksUserIds = groupedUserIdsByMarkTasks.Select(g => g.UserId).Distinct().ToArray();
            var userIds = stageTasksUserIds.Union(markTasksUserIds).ToArray();

            var groupedUserIds = userIds.Select(userId => new GroupedUserIdHoursDto
            {
                UserId = userId,
                TotalPlannedMinutes = GetTotalPlannedMinutes(userId, groupedUserIdsByStageTasks, groupedUserIdsByMarkTasks),
                TotalActualMinutes = GetTotalActualMinutes(userId, groupedUserIdsByStageTasks, groupedUserIdsByMarkTasks)
            }).ToArray();

            foreach (var group in groupedUserIds)
            {
                results.Add(new TotalEmployeeHoursModel
                {
                    Employee = await _getUserByIdQuery.ExecuteAsync(group.UserId), //todo: передавать на фронт только userId
                    TotalPlannedMinutes = group.TotalPlannedMinutes,
                    TotalActualMinutes = group.TotalActualMinutes
                });
            }

            return results.ToArray();
        }

        private int GetTotalPlannedMinutes(Guid userId, IEnumerable<GroupedUserIdHoursDto> dtos1,
            IEnumerable<GroupedUserIdHoursDto> dtos2)
        {
            return GetValue(dtos1, userId, g => g.TotalPlannedMinutes)
                + GetValue(dtos2, userId, g => g.TotalPlannedMinutes);
        }

        private int GetTotalActualMinutes(Guid userId, IEnumerable<GroupedUserIdHoursDto> dtos1,
            IEnumerable<GroupedUserIdHoursDto> dtos2)
        {
            return GetValue(dtos1, userId, g => g.TotalActualMinutes)
                + GetValue(dtos2, userId, g => g.TotalActualMinutes);
        }

        private int GetValue(IEnumerable<GroupedUserIdHoursDto> dtos, Guid userId,
            Func<GroupedUserIdHoursDto, int> func)
        {
            var dto = dtos.FirstOrDefault(g => g.UserId == userId);

            if (dto != null)
                return func(dto);

            return 0;
        }

        [Obfuscation(Exclude = true)]
        private class GroupedUserIdHoursDto
        {
            public Guid UserId { get; set; }
            public int TotalPlannedMinutes { get; set; }
            public int TotalActualMinutes { get; set; }
        }
    }
}
