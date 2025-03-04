using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Application.Infrastructure
{
    public interface IBreadCrumbsStorage
    {
        string[] GetBreadCrumbsByStage(Guid stageId);
        void SetBreadCrumbsByStage(Guid stageId, string[] path);
        string[] GetBreadCrumbsByStageMark(Guid stageMarkId);
        void SetBreadCrumbsByStageMark(Guid stageMarkId, string[] path);
    }
}
