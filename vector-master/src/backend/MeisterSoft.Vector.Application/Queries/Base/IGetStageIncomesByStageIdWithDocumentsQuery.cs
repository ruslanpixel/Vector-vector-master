using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Queries.Base
{
    public interface IGetStageIncomesByStageIdWithDocumentsQuery
    {
        Task<IEnumerable<StageIncome>> ExecuteAsync(Guid stageId);
    }
}
