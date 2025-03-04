using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Expenses
{
    public class GetExpenseByIdQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetStageExpenseByIdWithDocumentsQuery _getStageExpenseByIdWithDocumentsQuery;

        public GetExpenseByIdQuery(
            AccessToProjectChecker accessToProjectChecker,
            IGetStageExpenseByIdWithDocumentsQuery getStageExpenseByIdWithDocumentsQuery)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getStageExpenseByIdWithDocumentsQuery = getStageExpenseByIdWithDocumentsQuery;
        }

        public async Task<ExpenseGetModel> ExecuteAsync(Guid expenseId)
        {
            StageExpense expense = await _getStageExpenseByIdWithDocumentsQuery.ExecuteAsync(expenseId);

            if (expense == null)
                throw new EntityNotFoundException<StageExpense>(expenseId);

            await _accessToProjectChecker.CheckAccessByStage(expense.StageId);

            return new ExpenseGetModel(expense);
        }
    }
}
