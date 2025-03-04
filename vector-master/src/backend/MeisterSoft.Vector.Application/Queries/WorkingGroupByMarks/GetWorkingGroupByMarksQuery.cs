using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.WorkingGroupByMarks.Models;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.WorkingGroupByMarks
{
    public class GetWorkingGroupByMarksQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetWorkingGroupByMarksQuery(
            AccessToProjectChecker accessToProjectChecker,
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        //todo: пересмотреть
        public async Task<WorkingGroupByMarksModel[]> ExecuteAsync(Guid stageId)
        {
            if (await _existsQuery.ExecuteAsync<Stage>(stageId) == false)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByStage(stageId);

            var stageMarks = await _getQueryableQuery.Execute<StageMark>()
                .Where(sm => sm.StageId == stageId)
                .Where(sm => sm.Mark.ParentMarkId == null)
                .OrderBy(sm => sm.CreatedDate)
                .Select(sm => new MarkDto
                {
                    StageMarkId = sm.Id,
                    MarkId = sm.Mark.Id,
                    MarkName = sm.Mark.Title,
                    MarkIndex = 0,
                    StartDate = sm.StartDate,
                    EndDate = sm.EndDate,
                    MarkFullName = sm.Mark.Description,
                    StageMarkDescription = sm.Description,
                    StageMarkStatus = sm.Status
                })
                .ToArrayAsync();

            var stagePartMarks = await _getQueryableQuery.Execute<StageMark>()
                .Where(sm => sm.StageId == stageId)
                .Where(sm => sm.Mark.ParentMarkId != null)
                .OrderBy(sm => sm.CreatedDate)
                .Select(sm => new MarkDto
                {
                    StageMarkId = sm.Id,
                    MarkId = sm.Mark.Id,
                    MarkName = sm.Mark.ParentMark.Title,
                    MarkIndex = sm.Mark.Index,
                    StartDate = sm.StartDate,
                    EndDate = sm.EndDate,
                    MarkFullName = sm.Mark.ParentMark.Description,
                    StageMarkDescription = sm.Description,
                    StageMarkStatus = sm.Status
                })
                .ToArrayAsync();

            foreach (var partMark in stagePartMarks)
                partMark.MarkName = PartMarkTitleBuilder.Build(partMark.MarkName, partMark.MarkIndex);

            var allStageMarks = stageMarks
                .Union(stagePartMarks)
                .ToArray();

            var teams = await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(smtr => smtr.StageMark.StageId == stageId)
                .Select(smtr => new
                {
                    StageMarkId = smtr.StageMark.Id,
                    TeamId = smtr.Team.Id,
                    TeamName = smtr.Team.Name
                }).ToArrayAsync();

            var userTasksObjects = await _getQueryableQuery.Execute<UserTask>()
                .Where(ut => ut.Task.StageMarkId != null) // Только по задачам на марке
                .Where(ut => ut.Task.StageMark.StageId == stageId)
                .Where(ut => ut.IsDetached == false)
                .Select(ut => new
                {
                    StageMarkId = ut.Task.StageMark.Id,
                    UserId = ut.UserId,
                    TaskId = ut.Task.Id,
                    TaskName = ut.Task.Name,
                    TaskStartDate = ut.Task.StartDate,
                    TaskEndDate = ut.Task.EndDate,
                    UserTaskStatus = ut.Status
                }).ToArrayAsync();

            var tasksWithUsers = userTasksObjects
                .GroupBy(a => new
                {
                    a.StageMarkId,
                    a.TaskId,
                    a.TaskName,
                    a.TaskStartDate,
                    a.TaskEndDate
                })
                .Select(g => new IntermediateTaskDto
                {
                    StageMarkId = g.Key.StageMarkId,
                    TaskId = g.Key.TaskId,
                    TaskName = g.Key.TaskName,
                    TaskStartDate = g.Key.TaskStartDate,
                    TaskEndDate = g.Key.TaskEndDate,
                    UserIds = g.Select(item => item.UserId).ToArray(),
                    Status = g.Select(item => item.UserTaskStatus).GetAggregateStatus()
                }).ToArray();

            var tasksWithoutUsersObjects = await _getQueryableQuery.Execute<StageTask>()
               .Where(ut => ut.StageMarkId != null) // Только по задачам на марке
               .Where(ut => ut.StageMark.StageId == stageId)
               .Where(ut => ut.UserTasks.Any() == false) //Только задачи без людей
               .Select(ut => new
               {
                   StageMarkId = ut.StageMarkId,
                   TaskId = ut.Id,
                   TaskName = ut.Name,
                   TaskStartDate = ut.StartDate,
                   TaskEndDate = ut.EndDate
               }).ToArrayAsync();

            var tasksWithoutUsers = tasksWithoutUsersObjects.Select(a => new IntermediateTaskDto
            {
                StageMarkId = a.StageMarkId.GetValueOrDefault(),
                TaskId = a.TaskId,
                TaskName = a.TaskName,
                TaskStartDate = a.TaskStartDate,
                TaskEndDate = a.TaskEndDate,
                UserIds = new Guid[0],
                Status = UserTaskStatus.New
            }).ToArray();

            var tasks = tasksWithUsers.Union(tasksWithoutUsers).ToArray();

            return allStageMarks
                .Select(stageMark => new WorkingGroupByMarksModel
                {
                    StageMarkId = stageMark.StageMarkId,
                    MarkId = stageMark.MarkId,
                    MarkName = stageMark.MarkName,
                    MarkFullName = stageMark.MarkFullName,
                    StageMarkDescription = stageMark.StageMarkDescription,
                    StageMarkStatus = stageMark.StageMarkStatus,
                    DateRange = new DateRangeModel
                    {
                        Start = stageMark.StartDate,
                        End = stageMark.EndDate
                    },
                    LargestChildrenPeriod = GetLargestChildrenPeriod(stageMark.StageMarkId, tasks),
                    Teams = teams
                        .Where(team => team.StageMarkId == stageMark.StageMarkId)
                        .Select(team => new WorkingGroupByMarksTeamModel
                        {
                            Id = team.TeamId,
                            Name = team.TeamName
                        }).ToArray(),
                    Tasks = tasks
                        .Where(task => task.StageMarkId == stageMark.StageMarkId)
                        .Select(task => new WorkingGroupByMarksTaskModel
                        {
                            Id = task.TaskId,
                            Name = task.TaskName,
                            UserIds = task.UserIds,
                            Status = task.Status,
                            DateRange = new DateRangeModel
                            {
                                Start = task.TaskStartDate,
                                End = task.TaskEndDate
                            }
                        }).ToArray()
                }).ToArray();
        }

        //todo: в проекте и этапы прохождения логика объединить
        private DateRangeModel GetLargestChildrenPeriod(Guid stageMarkId, IEnumerable<IntermediateTaskDto> allTasks)
        {
            var tasks = allTasks
                .Where(task => task.StageMarkId == stageMarkId)
                .ToArray();

            if (tasks.Count() == 0)
                return null;

            DateTime minStartDate = tasks
                .Select(task => task.TaskStartDate)
                .Min();

            DateTime maxEndDate = tasks
                .Select(task => task.TaskEndDate)
                .Max();

            return new DateRangeModel(minStartDate, maxEndDate);
        }

        [Obfuscation(Exclude = true)]
        private class IntermediateTaskDto
        {
            public Guid StageMarkId { get; set; }
            public Guid TaskId { get; set; }
            public string TaskName { get; set; }
            public DateTime TaskStartDate { get; set; }
            public DateTime TaskEndDate { get; set; }
            public Guid[] UserIds { get; set; }
            public UserTaskStatus Status { get; set; }
        }

        [Obfuscation(Exclude = true)]
        private class MarkDto
        {
            public Guid StageMarkId { get; set; }
            public Guid MarkId { get; set; }
            public string MarkName { get; set; }
            public int MarkIndex { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string StageMarkDescription { get; set; }
            public string MarkFullName { get; set; }
            public StageMarkStatus StageMarkStatus { get; set; }
        }
    }
}
