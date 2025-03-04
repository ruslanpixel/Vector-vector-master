using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Application.Queries.Planning.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    public class PlanningReportDataCalculator
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public PlanningReportDataCalculator(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<PlanningReportDataModel[]> CalculateAsync()
        {
            return await CalculateByExpressionAsync(null);
        }

        public async Task<PlanningReportDataModel[]> CalculateAsync(DateTime from, DateTime to)
        {
            return await CalculateByExpressionAsync(utr => utr.Date >= from && utr.Date <= to);
        }

        private async Task<PlanningReportDataModel[]> CalculateByExpressionAsync(Expression<Func<UserTaskRelation, bool>> expression)
        {
            var query = _getQueryableQuery.Execute<UserTaskRelation>();

            if (expression != null)
                query = query.Where(expression);

            var allPlannedUserTasks = await query.Select(utr => new PlannedActualUserTaskDto
            {
                IsService = utr.UserTask.Task.StageId == null && utr.UserTask.Task.StageMarkId == null,
                ServiceTaskShortName = utr.UserTask.Task.ShortName,
                UserId = utr.UserTask.UserId,
                TaskId = utr.UserTask.TaskId,
                UserTaskId = utr.UserTask.Id,
                Date = utr.Date,
                PlannedMinutes = utr.PlannedMinutes,
                ActualMinutes = utr.Status == TimesheetStatus.Accepted ? utr.ActualMinutes : 0
            })
            .ToArrayAsync();

            var plannedUserTasksWithoutServiceTasks = allPlannedUserTasks
                 .Where(ut => ut.IsService == false)
                 .ToArray();

            var plannedUserTasksByServiceTasks = allPlannedUserTasks
                .Where(ut => ut.IsService)
                .ToArray();

            var userTaskPairs = plannedUserTasksWithoutServiceTasks
                .GroupBy(ut => new { ut.UserTaskId })
                .Select(g => new TaskUserPairDto
                {
                    UserTaskId = g.Key.UserTaskId,
                    UserId = g.First().UserId,
                    TaskId = g.First().TaskId
                })
                .ToArray();

            return userTaskPairs.Select(userTaskPair =>
            {
                var daysWithoutServiceTasks = plannedUserTasksWithoutServiceTasks
                    .Where(ut => ut.UserTaskId == userTaskPair.UserTaskId)
                    .Select(ut =>
                    {
                        string serviceTaskShortName =
                            GetShortName(plannedUserTasksByServiceTasks, userTaskPair.UserId, ut.Date);

                        return new PlanningReportDayModel(ut.Date, ut.PlannedMinutes, ut.ActualMinutes, serviceTaskShortName);
                    })
                    .ToArray();

                DateTime[] uniqueDatesByServiceTasksWithoutNormalTasks = plannedUserTasksByServiceTasks
                   .Where(ut => ut.UserId == userTaskPair.UserId)
                   .Where(ut => daysWithoutServiceTasks.Select(d => d.Date).Contains(ut.Date) == false)
                   .Select(ut => ut.Date)
                   .Distinct()
                   .ToArray();

                var daysByServiceTasks = uniqueDatesByServiceTasksWithoutNormalTasks
                   .Select(date =>
                       {
                           string serviceTaskShortName =
                                GetShortName(plannedUserTasksByServiceTasks, userTaskPair.UserId, date);

                           return new PlanningReportDayModel(date.Date, 0, 0, serviceTaskShortName);
                       })
                   .ToArray();

                var days = daysWithoutServiceTasks
                   .Union(daysByServiceTasks)
                   .ToArray();

                return new PlanningReportDataModel(userTaskPair.UserTaskId, userTaskPair.TaskId, userTaskPair.UserId, days);
            })
           .ToArray();
        }

        private static string GetShortName(PlannedActualUserTaskDto[] plannedUserTasksByServiceTasks, Guid userId, DateTime date)
        {
            //если есть сервисная таска в этот день на этого человека то берём первую
            var serviceTaskByUserAndDate = plannedUserTasksByServiceTasks
               .FirstOrDefault(uts => uts.UserId == userId && uts.Date == date.Date);

            if (serviceTaskByUserAndDate == null)
                return null;

            if (serviceTaskByUserAndDate.PlannedMinutes > 0)
                return serviceTaskByUserAndDate.ServiceTaskShortName;

            return null;
        }
    }
}
