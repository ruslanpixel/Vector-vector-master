using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetTotalBalanceQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetTotalBalanceQuery(
            IExistsQuery existsQuery,
            AccessToProjectChecker accessToProjectChecker,
            IGetQueryableQuery getQueryableQuery)
        {
            _existsQuery = existsQuery;
            _accessToProjectChecker = accessToProjectChecker;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<TotalBalanceModel> ExecuteAsync(Guid projectId)
        {
            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            decimal incomeSum = await _getQueryableQuery.Execute<StageIncome>()
                .Where(i => i.Stage.ProjectId == projectId)
                .SumAsync(i => i.Amount);

            decimal expenseSum = await _getQueryableQuery.Execute<StageExpense>()
                .Where(e => e.Stage.ProjectId == projectId)
                .SumAsync(e => e.Amount);

            return new TotalBalanceModel
            {
                TotalIncomes = incomeSum,
                TotalExpenses = expenseSum 
            };
        }
    }
}
