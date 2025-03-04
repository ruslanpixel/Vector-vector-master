using MeisterSoft.Common;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.LaborAccounting.Services
{
    public sealed class TaskCardModelsSourceService
    {
        private readonly StageIndexesTreeHelper _stageIndexesTreeHelper;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public TaskCardModelsSourceService(
            StageIndexesTreeHelper stageIndexesTreeHelper,
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery)
        {
            _stageIndexesTreeHelper = stageIndexesTreeHelper;
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TaskCardModel[]> GetAllTaskCards()
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            var taskCardModels = await _getQueryableQuery.Execute<UserTask>()
                .Where(userTask => userTask.UserId == currentUser.Id)
                .Where(userTask => userTask.Task.StageMarkId != null)
                .Select(userTask => new TaskCardModel
                {
                    Id = userTask.Task.Id,
                    Name = userTask.Task.Name,
                    Description = userTask.Task.Description,
                    StartDate = userTask.Task.StartDate,
                    EndDate = userTask.Task.EndDate,
                    CreatedById = userTask.Task.CreatedById,
                    CreatedDate = userTask.Task.CreatedDate.GetValueOrDefault(),
                    WhoAssignedId = userTask.CreatedById,
                    AssignedDate = userTask.CreatedDate.GetValueOrDefault(),
                    Status = userTask.Status,
                    UserTaskId = userTask.Id,
                    TotalPlannedMinutes = userTask.UserTaskRelations.Sum(utr => utr.PlannedMinutes),
                    TotalActualMinutes = userTask.UserTaskRelations.Sum(utr => utr.ActualMinutes),
                    ProjectId = userTask.Task.StageMark.Stage.Project.Id,
                    ProjectShortName = userTask.Task.StageMark.Stage.Project.ShortName,
                    ProjectName = userTask.Task.StageMark.Stage.Project.Name,
                    MarkId = userTask.Task.StageMark.Mark.Id,
                    StageMarkId = userTask.Task.StageMark.Id,
                    IsDetached = userTask.IsDetached,
                    DatesInDeclinedStatusCount = userTask.UserTaskRelations
                        .Where(utr => !utr.IsDeleted)
                        .Where(utr => utr.Status == TimesheetStatus.Declined)
                        .Count(),
                    StageId = userTask.Task.StageMark.Stage.Id
                })
                .OrderByDescending(taskCardModel => taskCardModel.EndDate)
                .ToArrayAsync();

            await FillStageNumbers(taskCardModels);

            return taskCardModels;
        }

        private async Task FillStageNumbers(TaskCardModel[] taskCardModels)
        {
            var projectIds = taskCardModels
                .Select(taskCardModel => taskCardModel.ProjectId)
                .Distinct()
                .ToArray();

            var treesByProjects = await GetStageIndexesTreesByProjects(projectIds);

            foreach (var taskCardModel in taskCardModels)
            {
                var projectId = taskCardModel.ProjectId;
                var stageId = taskCardModel.StageId;

                if (treesByProjects.TryGetValue(projectId, out var tree))
                    taskCardModel.StageNumber = GetPath(stageId, tree);
            }
        }

        private async Task<Dictionary<Guid, StageIndexesModel>> GetStageIndexesTreesByProjects(
            IReadOnlyCollection<Guid> projectIds)
        {
            var treesAsStrings = await _getQueryableQuery.Execute<Project>()
               .Where(project => projectIds.Contains(project.Id))
               .Select(project => new
               {
                   project.Id,
                   project.StageIndexesTree
               })
               .ToArrayAsync();

            return treesAsStrings.ToDictionary(
                a => a.Id,
                a => a.StageIndexesTree.TryDeserializeObject<StageIndexesModel>());
        }

        private string GetPath(Guid stageId, StageIndexesModel tree)
        {
            List<int> indexes = _stageIndexesTreeHelper.GetIndexes(stageId, tree.Stages);

            if (indexes == null)
                return string.Empty;

            return string.Join('.', indexes.Select(index => index + 1).ToArray());
        }
    }
}