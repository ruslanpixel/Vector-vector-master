using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Common;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Models.Stages;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Application.Helpers;

namespace MeisterSoft.Vector.Application.Queries.Stages
{
    public sealed class GetStagesTreeByProjectQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IStagesRepository _stagesRepository;
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetStagesTreeByProjectQuery(
            AccessToProjectChecker accessToProjectChecker,
            IStagesRepository stagesRepository,
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _stagesRepository = stagesRepository;
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<StageExtendNoteModel[]> ExecuteAsync(Guid projectId, bool withStageMarks)
        {
            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            var allStagesByProjectWithRoot = await _getQueryableQuery.Execute<Stage>(nameof(Stage.StageMarks))
               .Where(s => s.ProjectId == projectId)
               .ToArrayAsync();

            var rootStage = allStagesByProjectWithRoot.First(s => s.Name == Stage.RootStageName);

            return (await rootStage.Children.MapAsTreeAsync(
                map: async stage =>
                {
                    int tasksCount = await _getQueryableQuery.Execute<StageTask>()
                        .Where(task => task.StageId == stage.Id)
                        .CountAsync();

                    var stageNode = new StageExtendNoteModel();

                    stageNode.Id = stage.Id;
                    stageNode.Name = stage.Name;
                    stageNode.Description = stage.Description;
                    stageNode.DateRange = new DateRangeModel(stage.StartDate, stage.EndDate);
                    stageNode.TasksCount = tasksCount;
                    stageNode.Cost = stage.Cost;

                    if (withStageMarks)
                    {
                        stageNode.StageMarks = (await stage.StageMarks
                               .Where(stageMark => !stageMark.IsDeleted)
                               .SelectAsync(async stageMark =>
                               {
                                   int tasksOnStageMarkCount = await _getQueryableQuery.Execute<StageTask>()
                                       .Where(task => task.StageMarkId == stageMark.Id)
                                       .CountAsync();

                                   return new StageMarkNodeModel(stageMark, tasksOnStageMarkCount);
                               })).ToArray();
                    }

                    stageNode.StageMarksCount = stage.StageMarks.Count;

                    stageNode.IsSpecial = stage.IsSpecial;

                    stageNode.IncomesCount = await _stagesRepository.GetIncomesCount(stage.Id);
                    stageNode.ExpensesCount = await _stagesRepository.GetExpensesCount(stage.Id);
                    stageNode.DocumentsCount = await _stagesRepository.GetDocumentsCount(stage.Id);

                    return stageNode;
                },
                childrenSelector: s => s.Children,
                resultChildrenSetter: (r, rs) => r.Children = rs.ToArray(),
                orderByApplicator: e => e.OrderBy(s => s.DateRange.End))).ToArray();
        }
    }
}
