using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class IncomesClient : BaseClient
    {
        public IncomesClient(HttpClientFacade client) : base(client, "incomes")
        {

        }

        public async Task<Response<DocumentInfoModel[]>> GetAllDocuments(Guid incomeId)
        {
            return await Get<DocumentInfoModel[]>($"{incomeId}/documents");
        }

        public async Task<Response> AttachDocuments(Guid incomeId, IEnumerable<Guid> documentIds)
        {
            return await Post($"{incomeId}/attach-documents", documentIds);
        }

        public async Task<Response<IncomeGetModel[]>> GetAllIncomes(Guid stageId)
        {
            return await Get<IncomeGetModel[]>($"?stageId={stageId}");
        }

        public async Task<Response<IncomeGetModel>> CreateIncome(Guid stageId, IncomePostModel createIncomeModel)
        {
            return await Post<IncomeGetModel>($"?stageId={stageId}", createIncomeModel);
        }

        public async Task<Response> DeleteIncome(Guid incomeId)
        {
            return await Delete($"{incomeId}");
        }

        public async Task<Response> UpdateIncome(Guid incomeId, IncomePutModel updateIncomeModel)
        {
            return await Put($"{incomeId}", updateIncomeModel);
        }

        public async Task<Response<IncomeGetModel>> GetIncomeById(Guid incomeId)
        {
            return await Get<IncomeGetModel>($"{incomeId}");
        }
    }
}
