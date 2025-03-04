using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Tasks
{
    public sealed class GetTaskDetailQuery
    {
        private readonly ITeamsRepository _teamsRepository;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IExistsQuery _existsQuery;
        private readonly BreadCrumbsService _breadCrumbsService;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetTaskDetailQuery(
            ITeamsRepository teamsRepository,
            ICurrentUserStorage currentUserStorage,
            IExistsQuery existsQuery,
            BreadCrumbsService breadCrumbsService,
            IGetQueryableQuery getQueryableQuery)
        {
            _teamsRepository = teamsRepository;
            _currentUserStorage = currentUserStorage;
            _existsQuery = existsQuery;
            _breadCrumbsService = breadCrumbsService;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TaskDetailModel> ExecuteAsync(Guid taskId)
        {
            if (await _existsQuery.ExecuteAsync<StageTask>(taskId) == false)
                throw new EntityNotFoundException<StageTask>(taskId);

            var taskDetailModel = await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.Id == taskId)
                .Select(task => new TaskDetailModel
                {
                    ProjectId = task.StageMark.Stage.Project.Id,
                    ProjectName = task.StageMark.Stage.Project.Name,
                    StageMarkId = task.StageMark.Id,
                    TaskId = task.Id,
                    TaskName = task.Name,
                    TaskDescription = task.Description,
                    TaskStartDate = task.StartDate,
                    TaskEndDate = task.EndDate,
                    StageMarkStartDate = task.StageMark.StartDate,
                    StageMarkEndDate = task.StageMark.EndDate,
                    CreatedById = task.CreatedById,
                    MarkDescription = task.StageMark.Mark.ParentMarkId == null ? task.StageMark.Mark.Description
                        : task.StageMark.Mark.ParentMark.Description,
                    HasChangedAndDetachedUsers =
                        task.UserTasks.Any(userTask => !userTask.IsDeleted && userTask.IsDetached)
                }).FirstAsync();

            SetTaskDuration(taskDetailModel);
            SetStageMarkDuration(taskDetailModel);
            await SetPerformer(taskId, taskDetailModel);
            await SetDetachedPerformers(taskId, taskDetailModel);
            await SetTaskAggregateStatus(taskDetailModel);
            await SetPath(taskDetailModel);
            SetStageMarkAndRemoveFromPath(taskDetailModel);
            await SetIsEditable(taskDetailModel);
            await SetDatesInNewStatusCount(taskDetailModel);

            return taskDetailModel;
        }

        private async Task SetDatesInNewStatusCount(TaskDetailModel taskDetailModel)
        {
            if (taskDetailModel.Performer != null)
                taskDetailModel.DatesInNewStatusCount = await _getQueryableQuery.Execute<UserTaskRelation>()
                    .Where(utr => utr.UserTask.Id == taskDetailModel.Performer.UserTaskId)
                    .Where(utr => !utr.IsDeleted)
                    .Where(utr => utr.Status == TimesheetStatus.New && utr.ActualMinutes > 0)
                    .CountAsync();
        }

        private async Task SetIsEditable(TaskDetailModel task)
        {
            bool isEditable = false;

            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            if (currentUser.HasPermission(Api.Permissions.Tasks.Edit) && (task.TaskAggregateStatus == UserTaskStatus.New
                || task.TaskAggregateStatus == UserTaskStatus.Paused))
            {
                var teamIdsWithTaskCreaterUser = await _teamsRepository.GetTeamIdsWithUserId(task.CreatedById);
                var teamIdsWithCurrentUser = await _teamsRepository.GetTeamIdsWithUserId(currentUser.Id);

                var areIntersected = teamIdsWithTaskCreaterUser.Intersect(teamIdsWithCurrentUser).Any();

                if (areIntersected)
                    isEditable = true;
            }

            task.IsEditable = isEditable;
        }

        private void SetStageMarkAndRemoveFromPath(TaskDetailModel taskDetailModel)
        {
            taskDetailModel.StageMarkName = taskDetailModel.Path.First();
            taskDetailModel.Path = taskDetailModel.Path.Skip(1).ToArray();
        }

        private async Task SetPath(TaskDetailModel taskDetailModel)
        {
            var path = await _breadCrumbsService.GetBreadCrumbsByStageMark(taskDetailModel.StageMarkId);
            taskDetailModel.Path = path;
        }

        private static void SetTaskDuration(TaskDetailModel taskDetailModel)
        {
            taskDetailModel.TaskDuration = new DateRangeModel(
                            taskDetailModel.TaskStartDate, taskDetailModel.TaskEndDate);
        }

        private void SetStageMarkDuration(TaskDetailModel taskDetailModel)
        {
            taskDetailModel.StageMarkDuration = new DateRangeModel(
                         taskDetailModel.StageMarkStartDate, taskDetailModel.StageMarkEndDate);
        }

        private async Task SetPerformer(Guid taskId, TaskDetailModel taskDetailModel)
        {
            var userTask = await _getQueryableQuery.Execute<UserTask>()
                 .Where(ut => ut.TaskId == taskId && ut.IsDetached == false)
                 .Select(ut => new
                 {
                     ut.UserId,
                     ut.TeamId,
                     UserTaskId = ut.Id
                 })
                 .FirstOrDefaultAsync();

            if (userTask != null)
            {
                taskDetailModel.Performer = new TaskPerformerModel
                {
                    UserId = userTask.UserId,
                    TeamId = userTask.TeamId.GetValueOrDefault(),
                    UserTaskId = userTask.UserTaskId
                };

                taskDetailModel.UserTaskId = userTask.UserTaskId;
            }
        }

        private async Task SetDetachedPerformers(Guid taskId, TaskDetailModel taskDetailModel)
        {
            var userTasks = await _getQueryableQuery.Execute<UserTask>()
                 .Where(ut => ut.TaskId == taskId && ut.IsDetached == true)
                 .Select(ut => new
                 {
                     ut.UserId,
                     ut.TeamId,
                     UserTaskId = ut.Id
                 })
                 .ToArrayAsync();

            taskDetailModel.DetachedPerformers = userTasks
                .Select(userTask => new TaskPerformerModel
                {
                    UserId = userTask.UserId,
                    TeamId = userTask.TeamId.GetValueOrDefault(),
                    UserTaskId = userTask.UserTaskId
                })
                .ToArray();
        }

        private async Task SetTaskAggregateStatus(TaskDetailModel taskDetailModel)
        {
            taskDetailModel.TaskAggregateStatus = (await _getQueryableQuery.Execute<UserTask>()
                 .Where(ut => ut.TaskId == taskDetailModel.TaskId && ut.IsDetached == false)
                 .Select(ut => ut.Status)
                 .ToArrayAsync()).GetAggregateStatus();
        }
    }
}
