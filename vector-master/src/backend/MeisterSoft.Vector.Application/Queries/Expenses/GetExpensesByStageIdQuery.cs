using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Expenses
{
    public class GetExpensesByStageIdQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetStageExpensesByStageIdWithDocumentsQuery _getStageExpensesByStageIdWithDocuments;

        public GetExpensesByStageIdQuery(
            AccessToProjectChecker accessToProjectChecker,
            IGetByIdQuery getByIdQuery,
            IGetStageExpensesByStageIdWithDocumentsQuery getStageExpensesByStageIdWithDocuments)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getByIdQuery = getByIdQuery;
            _getStageExpensesByStageIdWithDocuments = getStageExpensesByStageIdWithDocuments;
        }

        public async Task<ExpenseGetModel[]> ExecuteAsync(Guid stageId)
        {
            Stage stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId);

            if (stage == null)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByStage(stageId);

            IEnumerable<StageExpense> expenses = await _getStageExpensesByStageIdWithDocuments.ExecuteAsync(stageId);

            return expenses
                .Select(expense => new ExpenseGetModel(expense))
                .ToArray();
        }
    }
}
