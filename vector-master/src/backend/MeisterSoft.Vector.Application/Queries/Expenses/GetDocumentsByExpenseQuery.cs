using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Expenses
{
    public sealed class GetDocumentsByExpenseQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IExistsQuery _existsQuery;
        private readonly GetDocumentsByQuery _getDocumentsByQuery;

        public GetDocumentsByExpenseQuery(
            AccessToProjectChecker accessToProjectChecker,
            IExistsQuery existsQuery,
            GetDocumentsByQuery getDocumentsByQuery)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _existsQuery = existsQuery;
            _getDocumentsByQuery = getDocumentsByQuery;
        }

        public async Task<DocumentInfoModel[]> ExecuteAsync(Guid expenseId)
        {
            if (await _existsQuery.ExecuteAsync<StageExpense>(expenseId) == false)
                throw new EntityNotFoundException<StageExpense>(expenseId);

            await _accessToProjectChecker.CheckAccessByExpense(expenseId);

            return await _getDocumentsByQuery.ExecuteAsync(condition: dr => dr.ExpenseId == expenseId);
        }
    }
}
