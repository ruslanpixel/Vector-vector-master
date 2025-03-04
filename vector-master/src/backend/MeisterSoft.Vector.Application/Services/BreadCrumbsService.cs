using MeisterSoft.Common;
using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Services
{
    //todo: добавить кеширование
    //todo: сбрасывать кеш при изм parent
    public class BreadCrumbsService
    {
        private readonly IBreadCrumbsStorage _breadCrumbsStorage;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public BreadCrumbsService(
            IBreadCrumbsStorage breadCrumbsStorage,
            IGetByIdQuery getByIdQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _breadCrumbsStorage = breadCrumbsStorage;
            _getByIdQuery = getByIdQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<string[]> GetBreadCrumbsByStage(Guid stageId)
        {
            //todo: расскомменить и заюзать path
            //string[] path = _breadCrumbsStorage.GetBreadCrumbsByStage(stageId);
            string[] path = null;

            if (path == null)
            {
                //todo: вытягивать только то что надо
                var stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId);

                if (stage == null)
                    throw new EntityNotFoundException<Stage>(stageId);

                var stages = await GetAllShortStagesByProject(stage.ProjectId);

                path = GetBreadCrumbs(stageId, stages);

                _breadCrumbsStorage.SetBreadCrumbsByStage(stageId, path);
            }

            return path;
        }

        public async Task<string[]> GetBreadCrumbsByStageMark(Guid stageMarkId)
        {
            //todo: расскомменить и заюзать path
            //string[] path = _breadCrumbsStorage.GetBreadCrumbsByStageMark(stageMarkId);
            string[] path = null;

            if (path == null)
            {
                //todo: вытягивать только то что надо
                var stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId,
                $"{nameof(StageMark.Stage)}",
                $"{nameof(StageMark.Mark)}.{nameof(Mark.ParentMark)}");

                if (stageMark == null)
                    throw new EntityNotFoundException<StageMark>(stageMarkId);

                var stages = await GetAllShortStagesByProject(stageMark.Stage.ProjectId);

                var result = new List<string>();

                string markTitle = null;

                if (stageMark.Mark.IsPartMark())
                    markTitle = stageMark.Mark.GetPartMarkTitle();
                else
                    markTitle = stageMark.Mark.Title;

                result.Add(markTitle);

                result.AddRange(GetBreadCrumbs(stageMark.StageId, stages));

                path = result.ToArray();

                _breadCrumbsStorage.SetBreadCrumbsByStageMark(stageMarkId, path);
            }

            return path;
        }

        public async Task<string[]> GetBreadCrumbsByTask(Guid taskId)
        {
            string[] path = null;

            if (path == null)
            {
                //todo: вытягивать только то что надо
                var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId);

                if (task == null)
                    throw new EntityNotFoundException<StageTask>(taskId);

                if (task.IsStageTask())
                    return await GetBreadCrumbsByStage(task.StageId.Value);

                if (task.IsMarkTask())
                    return await GetBreadCrumbsByStageMark(task.StageMarkId.Value);
            }

            return path;
        }

        private async Task<IEnumerable<ShortStage>> GetAllShortStagesByProject(Guid projectId)
        {
            return await _getQueryableQuery.Execute<Stage>()
                .Where(stage => stage.ProjectId == projectId && stage.Name != Stage.RootStageName)
                .Select(stage => new ShortStage { Id = stage.Id, ParrentId = stage.ParentId, Name = stage.Name })
                .AsNoTracking()
                .ToArrayAsync();
        }

        private static string[] GetBreadCrumbs(Guid firstStageId, IEnumerable<ShortStage> stages)
        {
            return stages.GetBreadCrumbs(
                firstId: firstStageId,
                idSelector: s => s.Id,
                parentIdSelector: s => s.ParrentId,
                resultSelector: s => s.Name).ToArray();
        }

        [Obfuscation(Exclude = true)]
        private class ShortStage
        {
            public Guid Id { get; set; }

            public Guid? ParrentId { get; set; }

            public string Name { get; set; }
        }
    }
}
