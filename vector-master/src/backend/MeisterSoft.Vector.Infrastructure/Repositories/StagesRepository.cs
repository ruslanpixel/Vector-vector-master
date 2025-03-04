using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Repositories
{
    public sealed class StagesRepository : IStagesRepository
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public StagesRepository(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<bool> StageHasBrothers(Stage stage)
        {
            return await _getQueryableQuery.Execute<Stage>()
                .AnyAsync(s => s.Id != stage.Id && s.ParentId == stage.ParentId);
        }

        public async Task<bool> StageHasIncomes(Guid stageId)
        {
            return await _getQueryableQuery.Execute<StageIncome>()
                .AnyAsync(income => income.StageId == stageId);
        }

        public async Task<bool> StageHasExpenses(Guid stageId)
        {
            return await _getQueryableQuery.Execute<StageExpense>()
                 .AnyAsync(expense => expense.StageId == stageId);
        }

        public async Task<bool> StageHasDocuments(Guid stageId)
        {
            return await _getQueryableQuery.Execute<DocumentRelation>()
                .AnyAsync(documentRelation => documentRelation.StageId == stageId);
        }

        public async Task<int> GetIncomesCount(Guid stageId)
        {
            return await _getQueryableQuery.Execute<StageIncome>()
                .CountAsync(income => income.StageId == stageId);
        }

        public async Task<int> GetExpensesCount(Guid stageId)
        {
            return await _getQueryableQuery.Execute<StageExpense>()
                 .CountAsync(expense => expense.StageId == stageId);
        }

        public async Task<int> GetDocumentsCount(Guid stageId)
        {
            return await _getQueryableQuery.Execute<DocumentRelation>()
                .CountAsync(documentRelation => documentRelation.StageId == stageId);
        }

        public async Task<Guid> GetProjectByStage(Guid stageId)
        {
            return await _getQueryableQuery.Execute<Stage>()
               .Where(stage => stage.Id == stageId)
               .Select(stage=>stage.ProjectId)
               .FirstOrDefaultAsync();
        }
    }
}
