using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Infrastructure.Repositories
{
    public interface IStagesRepository
    {
        Task<bool> StageHasBrothers(Stage stage);
        Task<bool> StageHasIncomes(Guid stageId);
        Task<bool> StageHasExpenses(Guid stageId);
        Task<bool> StageHasDocuments(Guid stageId);

        Task<int> GetIncomesCount(Guid stageId);
        Task<int> GetExpensesCount(Guid stageId);
        Task<int> GetDocumentsCount(Guid stageId);
        Task<Guid> GetProjectByStage(Guid stageId);
    }
}
