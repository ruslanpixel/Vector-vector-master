using System;
using MeisterSoft.Vector.Application.Infrastructure;
using Microsoft.Extensions.Caching.Memory;

namespace MeisterSoft.Vector.Infrastructure
{
    public class BreadCrumbsStorage : IBreadCrumbsStorage
    {
        private readonly IMemoryCache _memoryCache;

        public BreadCrumbsStorage(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public string[] GetBreadCrumbsByStage(Guid stageId)
        {
            return _memoryCache.Get<string[]>(GetStageKey(stageId));
        }

        public string[] GetBreadCrumbsByStageMark(Guid stageMarkId)
        {
            return _memoryCache.Get<string[]>(GetStageMarkKey(stageMarkId));
        }

        public void SetBreadCrumbsByStage(Guid stageId, string[] path)
        {
            _memoryCache.Set(GetStageKey(stageId), path);
        }

        public void SetBreadCrumbsByStageMark(Guid sageMarkId, string[] path)
        {
            _memoryCache.Set(GetStageMarkKey(sageMarkId), path);
        }

        private object GetStageKey(Guid stageId)
        {
            return $"BreadCrumbs:Stage:{stageId}";
        }

        private object GetStageMarkKey(Guid stageMarkId)
        {
            return $"BreadCrumbs:StageMark:{stageMarkId}";
        }
    }
}
