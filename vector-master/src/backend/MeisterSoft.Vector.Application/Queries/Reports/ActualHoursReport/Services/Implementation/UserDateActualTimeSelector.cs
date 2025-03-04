using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services.Implementation
{
    public class UserDateActualTimeSelector : IUserDateActualTimeSelector
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public UserDateActualTimeSelector(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<IEnumerable<UserDateActualTime>> GetUserDateActualTimes(DateTime from, DateTime to)
        {
            return await _getQueryableQuery.Execute<UserTaskRelation>()
                 .ByDates(from, to)
                 .Select(utr => new UserDateActualTime
                 {
                     UserId = utr.UserTask.UserId,
                     ActualMinutes = utr.ActualMinutes,
                     Date = utr.Date
                 })
                 .GroupBy(userDateActualTime => new { userDateActualTime.UserId, userDateActualTime.Date })
                 .Select(group => new UserDateActualTime
                 {
                     UserId = group.Key.UserId,
                     Date = group.Key.Date,
                     ActualMinutes = group.Sum(groupItem => groupItem.ActualMinutes)
                 })
                 .ToArrayAsync();
        }
    }
}
