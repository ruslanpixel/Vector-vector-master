using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class ExpensesClient : BaseClient
    {
        public ExpensesClient(HttpClientFacade client) : base(client, "expenses")
        {

        }

        public async Task<Response<DocumentInfoModel[]>> GetAllDocuments(Guid expenseId)
        {
            return await Get<DocumentInfoModel[]>($"{expenseId}/documents");
        }

        public async Task<Response> AttachDocuments(Guid expenseId, IEnumerable<Guid> documentIds)
        {
            return await Post("attach-documents", documentIds);
        }

        public async Task<Response<ExpenseGetModel[]>> GetAllExpenses(Guid expenseId)
        {
            return await Get<ExpenseGetModel[]>($"?stageId={expenseId}");
        }

        public async Task<Response> DeleteExpense(Guid expenseId)
        {
            return await Delete($"{expenseId}");
        }

        public async Task<Response> UpdateExpense(Guid expenseId, ExpensePutModel updateExpenseModel)
        {
            return await Put($"{expenseId}", updateExpenseModel);
        }

        public async Task<Response<ExpenseGetModel>> GetExpenseById(Guid expenseId)
        {
            return await Get<ExpenseGetModel>($"{expenseId}");
        }

        public async Task<Response<ExpenseGetModel>> CreateExpense(Guid stageId, ExpensePostModel createExpenseModel)
        {
            return await Post<ExpenseGetModel>($"?stageId={stageId}", createExpenseModel);
        }
    }
}
