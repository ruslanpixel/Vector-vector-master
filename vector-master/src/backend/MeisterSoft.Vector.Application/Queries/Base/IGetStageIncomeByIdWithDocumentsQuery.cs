using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Queries.Base
{
    public interface IGetStageIncomeByIdWithDocumentsQuery
    {
        Task<StageIncome> ExecuteAsync(Guid incomeId);
    }
}
