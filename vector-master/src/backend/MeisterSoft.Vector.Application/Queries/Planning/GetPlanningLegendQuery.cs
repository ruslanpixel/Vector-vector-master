using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public sealed class GetPlanningLegendQuery
    {
        private readonly WithPeriodExpressions _withPeriodExpressions;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetPlanningLegendQuery(
            WithPeriodExpressions withPeriodExpressions,
            IGetQueryableQuery getQueryableQuery)
        {
            _withPeriodExpressions = withPeriodExpressions;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<(PlanningLegendModel, Guid[])> ExecuteAsync(DateTime from, DateTime to, Guid currentUserId,
            PlannedFiltersModel plannedFiltersModel)
        {
            var projectIds = plannedFiltersModel.ProjectIds;
            var stageIds = plannedFiltersModel.StageIds;
            var markIds = plannedFiltersModel.MarkIds;
            var userIds = plannedFiltersModel.UserIds;
            var taskStatuses = plannedFiltersModel.TaskStatuses;
            var onlyWithDatesInNewStatusCount = plannedFiltersModel.OnlyWithDatesInNewStatusCount;

            var stageMarkIntersectionExpression
                = _withPeriodExpressions.GetIntersectionExpression<StageMark>(from, to);

            var query = _getQueryableQuery.Execute<UserTeam>()
                     .Where(userTeam => userTeam.UserId == currentUserId)
                     .SelectMany(userTeam => userTeam.Team.StageMarkTeamRelations)
                     .Where(smtr => !smtr.IsDeleted)
                     .Select(smtr => smtr.StageMark)
                     .OrderByDescending(sm => sm.CreatedDate)
                     .Where(stageMarkIntersectionExpression)
                     .Distinct()
                     .Select(sm => new StageMarkValue
                     {
                         MarkId = sm.MarkId,
                         StageMarkId = sm.Id,
                         StageMarkName = sm.Mark.Title //todo: partMarkName
                                ?? sm.Mark.ParentMark.Title + " " + (sm.Mark.Index + 1),
                         StageMarkFullName = sm.Mark.ParentMarkId == null ? sm.Mark.Description
                            : sm.Mark.ParentMark.Description,
                         StageMarkStatus = sm.Status,
                         StageMarkStartDate = sm.StartDate,
                         StageMarkEndDate = sm.EndDate,
                         StageId = sm.Stage.Id,
                         StageName = sm.Stage.Name,
                         StageStartDate = sm.Stage.StartDate,
                         StageEndDate = sm.Stage.EndDate,
                         ProjectId = sm.Stage.Project.Id,
                         ProjectName = sm.Stage.Project.Name,
                         ProjectContractNumber = sm.Stage.Project.ContractNumber,
                         ProjectCode = sm.Stage.Project.Code,
                         ProjectStartDate = sm.Stage.Project.StartDate,
                         ProjectEndDate = sm.Stage.Project.EndDate
                     });

            if (projectIds != null)
                query = query.Where(stageMarkValue => projectIds.Contains(stageMarkValue.ProjectId));

            if (stageIds != null)
                query = query.Where(stageMarkValue => stageIds.Contains(stageMarkValue.StageId));

            if (markIds != null)
                query = query.Where(stageMarkValue => markIds.Contains(stageMarkValue.MarkId));

            var stageMarks = await query
                .ToArrayAsync();

            var stageMarkIds = stageMarks
                .Select(sm => sm.StageMarkId)
                .ToArray();

            var tasksQuery = _getQueryableQuery.Execute<UserTask>()
                 .Where(userTask => stageMarkIds.Contains(userTask.Task.StageMark.Id))
                 .Where(userTask => userTask.Task.StageMarkId != null)
                 .Where(userTask => (userTask.IsDetached == true && userTask.Status == UserTaskStatus.Done) == false)
                 .Select(userTask => new UserTaskProjection
                 {
                     StageMarkId = userTask.Task.StageMark.Id,
                     TaskId = userTask.Task.Id,
                     TaskName = userTask.Task.Name,
                     TaskStartDate = userTask.Task.StartDate,
                     TaskEndDate = userTask.Task.EndDate,
                     UserId = userTask.UserId,
                     UserTaskId = userTask.Id,
                     TeamId = userTask.TeamId,
                     UserTaskStatus = userTask.Status,
                     DatesInNewStatusCount = userTask.UserTaskRelations
                         .Where(utr => !utr.IsDeleted)
                         .Where(utr => utr.Status == TimesheetStatus.New && utr.ActualMinutes > 0)
                         .Count()
                 });

            if (onlyWithDatesInNewStatusCount)
                tasksQuery = tasksQuery.Where(a => a.DatesInNewStatusCount > 0);

            var tasks = await tasksQuery
                .ToArrayAsync();

            var tasksWithoutPerformers = onlyWithDatesInNewStatusCount ? new UserTaskProjection[0]
                : await _getQueryableQuery.Execute<StageTask>()
                .Where(task => stageMarkIds.Contains(task.StageMark.Id))
                .Where(task => task.StageMarkId != null)
                .Where(task => !task.UserTasks.Where(userTask => !userTask.IsDeleted && !userTask.IsDetached).Any())
                .Select(task => new UserTaskProjection
                {
                    StageMarkId = task.StageMark.Id,
                    TaskId = task.Id,
                    TaskName = task.Name,
                    TaskStartDate = task.StartDate,
                    TaskEndDate = task.EndDate,
                    DatesInNewStatusCount = 0
                })
                .ToArrayAsync();

            var teamsByMarks = await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(smtr => stageMarkIds.Contains(smtr.StageMarkId))
                .Select(smtr => new
                {
                    smtr.StageMarkId,
                    smtr.TeamId,
                    TeamName = smtr.Team.Name
                })
                .ToArrayAsync();

            var tasksWithHasChangedAndDetachedUsers = await _getQueryableQuery.Execute<StageTask>()
              .Where(task => stageMarkIds.Contains(task.StageMark.Id))
              .Where(task => task.StageMarkId != null)
              .Select(task => new
              {
                  TaskId = task.Id,
                  HasChangedAndDetachedUsers =
                    task.UserTasks.Any(userTask => !userTask.IsDeleted && !userTask.IsDetached) == false &&
                    task.UserTasks.Any(userTask => !userTask.IsDeleted && userTask.IsDetached)
              })
              .ToArrayAsync();

            return (new PlanningLegendModel
            {
                Projects = CreateProjectsTree()
            }, tasks.Select(t => t.UserId).Distinct().ToArray());

            PlanningLegendProjectModel[] CreateProjectsTree()
            {
                return stageMarks
                    .GroupBy(stageMark =>
                     new
                     {
                         stageMark.ProjectId,
                         stageMark.ProjectName,
                         stageMark.ProjectCode,
                         stageMark.ProjectContractNumber,
                         stageMark.ProjectStartDate,
                         stageMark.ProjectEndDate
                     })
                    .Select(projectGroup => new PlanningLegendProjectModel
                    {
                        ProjectId = projectGroup.Key.ProjectId,
                        ProjectName = projectGroup.Key.ProjectName,
                        ProjectContractNumber = projectGroup.Key.ProjectContractNumber,
                        ProjectCode = projectGroup.Key.ProjectCode,
                        Duration = new DateRangeModel
                        {
                            Start = projectGroup.Key.ProjectStartDate,
                            End = projectGroup.Key.ProjectEndDate
                        },
                        Stages = projectGroup
                            .GroupBy(stage => new
                            {
                                stage.StageId,
                                stage.StageName,
                                stage.StageStartDate,
                                stage.StageEndDate
                            })
                            .Select(stageGroup => new PlanningLegendStageModel
                            {
                                StageId = stageGroup.Key.StageId,
                                StageName = stageGroup.Key.StageName,
                                Duration = new DateRangeModel
                                {
                                    Start = stageGroup.Key.StageStartDate,
                                    End = stageGroup.Key.StageEndDate
                                },
                                StageMarks = stageGroup
                                    .GroupBy(stageMark => new
                                    {
                                        stageMark.StageMarkId,
                                        stageMark.StageMarkName,
                                        stageMark.StageMarkStartDate,
                                        stageMark.StageMarkEndDate,
                                        stageMark.MarkId,
                                        stageMark.StageMarkFullName,
                                        stageMark.StageMarkStatus
                                    })
                                    .Select(stageMarkGroup =>
                                    {
                                        var result = new PlanningLegendStageMarkModel
                                        {
                                            StageMarkId = stageMarkGroup.Key.StageMarkId,
                                            MarkId = stageMarkGroup.Key.MarkId,
                                            StageMarkName = stageMarkGroup.Key.StageMarkName,
                                            StageMarkFullName = stageMarkGroup.Key.StageMarkFullName,
                                            StageMarkStatus = stageMarkGroup.Key.StageMarkStatus,
                                            Duration = new DateRangeModel
                                            {
                                                Start = stageMarkGroup.Key.StageMarkStartDate,
                                                End = stageMarkGroup.Key.StageMarkEndDate
                                            },
                                            Teams = teamsByMarks
                                            .Where(teamByMark => teamByMark.StageMarkId == stageMarkGroup
                                                .Key.StageMarkId)
                                            .Select(teamByMark => new PlanningLegendTeamModel
                                            {
                                                TeamId = teamByMark.TeamId,
                                                TeamName = teamByMark.TeamName
                                            }).ToArray()
                                        };

                                        var userTasksWithPerformers = tasks
                                            .Where(task => task.StageMarkId == stageMarkGroup.Key.StageMarkId)
                                            .Select(task => new PlanningLegendUserTaskModel
                                            {
                                                TaskId = task.TaskId,
                                                TaskName = task.TaskName,
                                                Duration = new DateRangeModel
                                                {
                                                    Start = task.TaskStartDate,
                                                    End = task.TaskEndDate
                                                },
                                                TeamId = task.TeamId,
                                                UserTaskId = task.UserTaskId,
                                                UserId = task.UserId,
                                                UserTaskStatus = task.UserTaskStatus,
                                                DatesInNewStatusCount = task.DatesInNewStatusCount

                                            }).ToArray();

                                        var userTasksWithoutPerformers = tasksWithoutPerformers
                                            .Where(task => task.StageMarkId == stageMarkGroup.Key.StageMarkId)
                                            .Select(task => new PlanningLegendUserTaskModel
                                            {
                                                TaskId = task.TaskId,
                                                TaskName = task.TaskName,
                                                Duration = new DateRangeModel
                                                {
                                                    Start = task.TaskStartDate,
                                                    End = task.TaskEndDate
                                                },
                                                TeamId = null,
                                                UserTaskId = null,
                                                UserId = null,
                                                UserTaskStatus = UserTaskStatus.New,
                                                DatesInNewStatusCount = task.DatesInNewStatusCount

                                            }).ToArray();

                                        var userTasksQuery = userTasksWithPerformers
                                            .Union(userTasksWithoutPerformers);

                                        if (userIds != null)
                                            userTasksQuery = userTasksQuery.Where(userTask => userIds
                                                .Contains(userTask.UserId.GetValueOrDefault()));

                                        if (taskStatuses != null)
                                            userTasksQuery = userTasksQuery.Where(userTask => taskStatuses
                                                .Contains(userTask.UserTaskStatus));

                                        result.UserTasks = userTasksQuery.ToArray();

                                        foreach (var userTask in result.UserTasks)
                                            userTask.HasChangedAndDetachedUsers = tasksWithHasChangedAndDetachedUsers
                                            .FirstOrDefault(t => t.TaskId == userTask.TaskId)?.HasChangedAndDetachedUsers ?? false;

                                        return result;
                                    }).ToArray()
                            }).ToArray()
                    }).ToArray();
            }
        }

        [Obfuscation(Exclude = true)]
        private class StageMarkValue
        {
            public Guid StageMarkId { get; set; }
            public string StageMarkName { get; set; }
            public DateTime StageMarkStartDate { get; set; }
            public DateTime StageMarkEndDate { get; set; }
            public Guid StageId { get; set; }
            public string StageName { get; set; }
            public DateTime StageStartDate { get; set; }
            public DateTime StageEndDate { get; set; }
            public Guid ProjectId { get; set; }
            public string ProjectName { get; set; }
            public DateTime ProjectStartDate { get; set; }
            public DateTime ProjectEndDate { get; set; }
            public string ProjectContractNumber { get; set; }
            public string ProjectCode { get; set; }
            public Guid MarkId { get; set; }
            public string StageMarkFullName { get; set; }
            public StageMarkStatus StageMarkStatus { get; set; }
        }

        [Obfuscation(Exclude = true)]
        private class UserTaskProjection
        {
            public Guid StageMarkId { get; set; }
            public Guid TaskId { get; set; }
            public string TaskName { get; set; }
            public DateTime TaskStartDate { get; set; }
            public DateTime TaskEndDate { get; set; }
            public Guid UserId { get; set; }
            public Guid UserTaskId { get; set; }
            public Guid? TeamId { get; set; }
            public UserTaskStatus UserTaskStatus { get; set; }
            public int DatesInNewStatusCount { get; set; }
        }
    }
}
