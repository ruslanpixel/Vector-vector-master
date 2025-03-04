using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class UserTasksRepository : IUserTasksRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public UserTasksRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<int> GetCurrentServiceTaskTime(Guid userId, Guid serviceTaskId, DateTime date)
        {
            return await GetCurrentTime(userId, serviceTaskId, date, utr => utr.PlannedMinutes);
        }

        public async Task<int> GetCurrentPlannedMinutes(Guid userId, Guid taskId, DateTime date)
        {
            return await GetCurrentTime(userId, taskId, date, utr => utr.PlannedMinutes);
        }

        public async Task<Dictionary<DateTime, int>> GetTotalServiceTaskTime(Guid userId, DateTime[] dates)
        {
            return await _getQueryableQuery.Execute<UserTaskRelation>()
              .ByUser(userId)
              .ByOnlyServiceTasks()
              .ByDates(dates)
              .Select(utr => new { utr.Date, ServiceTaskTime = utr.PlannedMinutes })
              .GroupBy(a => a.Date)
              .Select(g => new
              {
                  Date = g.Key,
                  TotalServiceTaskTime = g.Sum(gItem => gItem.ServiceTaskTime)
              })
              .ToDictionaryAsync(a => a.Date, e => e.TotalServiceTaskTime);
        }

        public async Task<Dictionary<DateTime, int>> GetTotalPlannedMinutesForAllTasks(Guid userId, DateTime[] dates)
        {
            return await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByUser(userId)
                .ByDates(dates)
                .Select(utr => new { utr.Date, utr.PlannedMinutes })
                .GroupBy(a => a.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalPlannedMinutes = g.Sum(gItem => gItem.PlannedMinutes)
                })
                .ToDictionaryAsync(a => a.Date, e => e.TotalPlannedMinutes);
        }

        public async Task<Dictionary<Guid, (DateTime date, int totalPlannedMinutes)[]>>
            GetTotalPlannedMinutesForAllTasks(Guid[] userIds, DateTime from, DateTime to)
        {
            var result = await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByUsers(userIds)
                .ByDates(from, to)
                .Select(utr => new { utr.Date, utr.UserTask.UserId, utr.PlannedMinutes })
                .GroupBy(a => new { a.Date, a.UserId })
                .Select(g => new
                {
                    g.Key.Date,
                    g.Key.UserId,
                    TotalPlannedMinutes = g.Sum(gItem => gItem.PlannedMinutes)
                })
                .ToArrayAsync();

            return result.GroupBy(a => a.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    Dates = g.Select(a => (a.Date, a.TotalPlannedMinutes)).ToArray()
                })
                .ToDictionary(k => k.UserId, v => v.Dates);
        }

        public async Task<int> GetCurrentActualMinutes(Guid userId, Guid taskId, DateTime date)
        {
            return await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByTask(taskId)
                .ByUser(userId)
                .ByDate(date)
                .Select(utr => utr.ActualMinutes)
                .FirstOrDefaultAsync();
        }

        public async Task<int> GetTotalActualMinutesForAllTasks(Guid userId, DateTime date)
        {
            return await _getQueryableQuery.Execute<UserTaskRelation>()
                .ByUser(userId)
                .ByDate(date)
                .Select(utr => utr.ActualMinutes)
                .SumAsync();
        }

        private async Task<int> GetCurrentTime(Guid userId, Guid taskId, DateTime date, Expression<Func<UserTaskRelation, int>> timeSelector)
        {
            return await _getQueryableQuery.Execute<UserTaskRelation>()
              .ByUser(userId)
              .ByTask(taskId)
              .ByDate(date)
              .Select(timeSelector)
              .FirstOrDefaultAsync();
        }
    }
}
