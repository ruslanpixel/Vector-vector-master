using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Expenses
{
    public class AttachDocumentsToExpenseCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IExistsQuery _existsQuery;
        private readonly IUpdateCommand _updateCommand;

        public AttachDocumentsToExpenseCommand(
            AccessToProjectChecker accessToProjectChecker,
            IGetByIdQuery getByIdQuery,
            IExistsQuery existsQuery,
            IUpdateCommand updateCommand)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getByIdQuery = getByIdQuery;
            _existsQuery = existsQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid expenseId, IEnumerable<Guid> documentIds)
        {
            if (await _existsQuery.ExecuteAsync<Document>(documentIds) == false)
                throw new NotFoundException("documentIds contains nonexistent id");

            var expense = await _getByIdQuery.ExecuteAsync<StageExpense>(expenseId,
                $"{nameof(StageExpense.DocumentRelations)}");

            if (expense == null)
                throw new EntityNotFoundException<StageIncome>(expenseId);

            await _accessToProjectChecker.CheckAccessByStage(expense.StageId);

            expense.AttachDocuments(documentIds);

            await _updateCommand.ExecuteAsync(expense);
        }
    }
}
