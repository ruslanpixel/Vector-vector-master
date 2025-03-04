using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Incomes
{
    public class GetDocumentsByIncomeQuery
    {
        private readonly IIncomesRepository _incomesRepository;
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IExistsQuery _existsQuery;
        private readonly GetDocumentsByQuery _getDocumentsByQuery;

        public GetDocumentsByIncomeQuery(
            IIncomesRepository incomesRepository,
            AccessToProjectChecker accessToProjectChecker,
            IExistsQuery existsQuery,
            GetDocumentsByQuery getDocumentsByQuery)
        {
            _incomesRepository = incomesRepository;
            _accessToProjectChecker = accessToProjectChecker;
            _existsQuery = existsQuery;
            _getDocumentsByQuery = getDocumentsByQuery;
        }

        public async Task<DocumentInfoModel[]> ExecuteAsync(Guid incomeId)
        {
            if (await _existsQuery.ExecuteAsync<StageIncome>(incomeId) == false)
                throw new EntityNotFoundException<StageIncome>(incomeId);

            await _accessToProjectChecker.CheckAccessByIncome(incomeId);

            return await _getDocumentsByQuery.ExecuteAsync(condition: dr => dr.IncomeId == incomeId);
        }
    }
}
