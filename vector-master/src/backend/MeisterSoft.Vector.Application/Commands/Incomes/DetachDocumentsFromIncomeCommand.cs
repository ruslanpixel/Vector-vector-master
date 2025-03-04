using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Incomes
{
    public class DetachDocumentsFromIncomeCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IExistsQuery _existsQuery;
        private readonly IUpdateCommand _updateCommand;

        public DetachDocumentsFromIncomeCommand(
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

        public async Task ExecuteAsync(Guid incomeId, IEnumerable<Guid> documentIds)
        {
            if (await _existsQuery.ExecuteAsync<Document>(documentIds) == false)
                throw new NotFoundException("documentIds contains nonexistent id");

            var income = await _getByIdQuery.ExecuteAsync<StageIncome>(incomeId,
              $"{nameof(StageIncome.DocumentRelations)}");

            if (income == null)
                throw new EntityNotFoundException<StageIncome>(incomeId);

            await _accessToProjectChecker.CheckAccessByStage(income.StageId);

            income.DetachDocuments(documentIds);

            await _updateCommand.ExecuteAsync(income);
        }
    }
}
