using System;
using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public static class UserTaskRelationQueryableExtensions
    {
        public static IQueryable<UserTaskRelation> ByProject(this IQueryable<UserTaskRelation> query, Guid projectId)
        {
            return query.Where(utr => utr.UserTask.Task.StageMark.Stage.Project.Id == projectId);
        }

        public static IQueryable<UserTaskRelation> ByProjects(this IQueryable<UserTaskRelation> query,
            IEnumerable<Guid> projectIds)
        {
            return query.Where(utr => projectIds.Contains(utr.UserTask.Task.StageMark.Stage.ProjectId));
        }

        public static IQueryable<UserTaskRelation> ByDates(this IQueryable<UserTaskRelation> query,
            DateTime from, DateTime to)
        {
            return query.Where(utr => utr.Date.Date >= from && utr.Date.Date <= to);
        }

        public static IQueryable<UserTaskRelation> ByDatesWithDefaultDate(this IQueryable<UserTaskRelation> query,
            DateTime from, DateTime to)
        {
            return query.Where(utr => utr.Date.Date >= from && utr.Date.Date <= to
                                      || utr.Date == UserTask.DefaultDateToSetPlannedHoursAfterAttachedUser);
        }

        public static IQueryable<UserTaskRelation> ByDates(this IQueryable<UserTaskRelation> query,
            IEnumerable<DateTime> dates)
        {
            return query.Where(utr => dates.Contains(utr.Date.Date));
        }

        public static IQueryable<UserTaskRelation> ByDate(this IQueryable<UserTaskRelation> query,
            DateTime date)
        {
            return query.Where(utr => utr.Date.Date == date.Date);
        }

        public static IQueryable<UserTaskRelation> ByUser(this IQueryable<UserTaskRelation> query,
            Guid userId)
        {
            return query.Where(utr => utr.UserTask.UserId == userId);
        }

        public static IQueryable<UserTaskRelation> ByTask(this IQueryable<UserTaskRelation> query,
            Guid taskId)
        {
            return query.Where(utr => utr.UserTask.TaskId == taskId);
        }

        public static IQueryable<UserTaskRelation> ByUserTask(this IQueryable<UserTaskRelation> query,
            Guid userTaskId)
        {
            return query.Where(utr => utr.UserTask.Id == userTaskId);
        }

        public static IQueryable<UserTaskRelation> WithoutDefaultDate(this IQueryable<UserTaskRelation> query)
        {
            return query.Where(utr => utr.Date != UserTask.DefaultDateToSetPlannedHoursAfterAttachedUser);
        }

        public static IQueryable<UserTaskRelation> ByUsers(this IQueryable<UserTaskRelation> query,
            IEnumerable<Guid> userIds)
        {
            return query.Where(utr => userIds.Contains(utr.UserTask.UserId));
        }

        public static IQueryable<UserTaskRelation> ByOnlyStageMarks(this IQueryable<UserTaskRelation> query)
        {
            return query.Where(utr => utr.UserTask.Task.StageMark != null);
        }

        public static IQueryable<UserTaskRelation> ByOnlyServiceTasks(this IQueryable<UserTaskRelation> query)
        {
            return query.Where(utr => utr.UserTask.Task.StageMark == null && utr.UserTask.Task.Stage == null);
        }

        public static IQueryable<UserTaskRelation> ByAllowedUser(this IQueryable<UserTaskRelation> query,
            Guid allowedUserId)
        {
            return query.Where(utr => utr.UserTask.Task.StageMark.Stage.Project.AllowedUsers
                .Any(allowedUser => allowedUser.UserId == allowedUserId));
        }

        public static IQueryable<UserTaskRelation> ByTeamleader(this IQueryable<UserTaskRelation> query,
            Guid teamleaderId)
        {
            // Если на марке есть команда с этим человеком
            return query.Where(utr => utr.UserTask.Task.StageMark.StageMarkTeamRelations
                .Where(smtr => !smtr.IsDeleted && !smtr.Team.IsDeleted)
                .SelectMany(smtr => smtr.Team.Users)
                .Where(u => !u.IsDeleted)
                .Any(u => u.UserId == teamleaderId));
        }

        public static IQueryable<UserTaskRelation> ByTeamOnStageMark(this IQueryable<UserTaskRelation> query,
            Guid teamId)
        {
            return query.Where(utr => utr.UserTask.Task.StageMark.StageMarkTeamRelations
                .Where(smtr => !smtr.IsDeleted)
                .Select(smtr => smtr.TeamId)
                .Any(t => t == teamId));
        }

        public static IQueryable<UserTaskRelation> ByTeam(this IQueryable<UserTaskRelation> query,
            Guid teamId)
        {
            return query.Where(utr => utr.UserTask.TeamId == teamId);
        }

        public static IQueryable<UserTaskRelation> ByTeams(this IQueryable<UserTaskRelation> query,
            IEnumerable<Guid> teamIds)
        {
            var nullableTeamids = teamIds
                .Select(teamId => new Guid?(teamId))
                .ToArray();

            return query.Where(utr => nullableTeamids.Contains(utr.UserTask.TeamId));
        }

        public static IQueryable<UserTaskRelation> ByTeamNotNull(this IQueryable<UserTaskRelation> query)
        {
            return query.Where(utr => utr.UserTask.TeamId != null);
        }

        public static IQueryable<UserTaskRelation> ByTasksCreatedByUser(this IQueryable<UserTaskRelation> query,
            Guid userId)
        {
            return query.Where(utr => utr.UserTask.Task.CreatedById == userId);
        }

        public static IQueryable<UserTaskRelation> ByTasksCreatedByUsers(this IQueryable<UserTaskRelation> query,
            IEnumerable<Guid> userIds)
        {
            return query.Where(utr => userIds.Contains(utr.UserTask.Task.CreatedById));
        }
    }
}