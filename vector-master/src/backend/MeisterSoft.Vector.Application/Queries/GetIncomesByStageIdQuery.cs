using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetIncomesByStageIdQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetStageIncomesByStageIdWithDocumentsQuery _getStageIncomesByStageIdWithDocuments;

        public GetIncomesByStageIdQuery(
            IExistsQuery existsQuery,
            AccessToProjectChecker accessToProjectChecker,
            IGetStageIncomesByStageIdWithDocumentsQuery getStageIncomesByStageIdWithDocuments)
        {
            _existsQuery = existsQuery;
            _accessToProjectChecker = accessToProjectChecker;
            _getStageIncomesByStageIdWithDocuments = getStageIncomesByStageIdWithDocuments;
        }

        public async Task<IncomeGetModel[]> ExecuteAsync(Guid stageId)
        {
            if (await _existsQuery.ExecuteAsync<Stage>(stageId) == false)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByStage(stageId);

            var incomes = await _getStageIncomesByStageIdWithDocuments.ExecuteAsync(stageId);

            return incomes
                .Select(stageIncome => new IncomeGetModel(stageIncome))
                .ToArray();
        }
    }
}
