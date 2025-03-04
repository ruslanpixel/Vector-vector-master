using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetIncomeByIdQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetStageIncomeByIdWithDocumentsQuery _getStageIncomeByIdWithDocuments;

        public GetIncomeByIdQuery(
            AccessToProjectChecker accessToProjectChecker,
            IGetStageIncomeByIdWithDocumentsQuery getStageIncomeByIdWithDocuments)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getStageIncomeByIdWithDocuments = getStageIncomeByIdWithDocuments;
        }

        public async Task<IncomeGetModel> ExecuteAsync(Guid incomeId)
        {
            var income = await _getStageIncomeByIdWithDocuments.ExecuteAsync(incomeId);

            if (income == null)
                throw new EntityNotFoundException<StageIncome>(incomeId);

            await _accessToProjectChecker.CheckAccessByStage(income.StageId);

            return new IncomeGetModel(income);
        }
    }
}
