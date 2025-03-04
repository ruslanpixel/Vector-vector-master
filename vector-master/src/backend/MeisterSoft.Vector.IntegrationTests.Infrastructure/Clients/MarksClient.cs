using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.PartMarks;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class MarksClient : BaseClient
    {
        public MarksClient(HttpClientFacade client) : base(client, "marks")
        {

        }

        public async Task<Response<MarkModel[]>> GetAll()
        {
            return await Get<MarkModel[]>($"");
        }

        public async Task<Response<MarkModel>> GetMarkById(Guid markId)
        {
            return await Get<MarkModel>($"{markId}");
        }

        public async Task<Response<MarkModel>> CreateMark(Guid folderId, CreateMarkModel createMarkModel)
        {
            //todo: убрать из клиента в extension
            createMarkModel.FolderId = folderId;
            if (createMarkModel.TeamIds == null)
                createMarkModel.TeamIds = new Guid[0];

            return await Post<MarkModel>($"", createMarkModel);
        }

        public async Task<Response> UpdateMark(Guid markId, UpdateMarkModel updateMarkModel)
        {
            return await Put($"{markId}", updateMarkModel);
        }

        public async Task<Response> DeleteMark(Guid markId)
        {
            return await Delete($"{markId}");
        }

        public async Task<Response<MarkParameterModel[]>> GetMarkParameters(Guid markOrPartMarkId)
        {
            return await Get<MarkParameterModel[]>($"{markOrPartMarkId}/parameters");
        }

        public async Task<Response> SetOrderByMark(Guid markId, Guid[] templateTaskIds)
        {
            return await Put($"{markId}/template-tasks-order", templateTaskIds);
        }

        public async Task<Response<TemplateTaskModel[]>> CreateTemplateTasksFromFile(Guid markId, string fileName,
            string contentType, Stream stream)
        {
            var content = new FileContent(fileName, contentType, stream);
            var response = await _client.PostAsync($"api/marks/{markId}/template-tasks-from-file", content);

            return await Response.CreateValueResponse<TemplateTaskModel[]>(response);
        }

        public async Task<Response> SetCheckList(Guid markId, CheckListModel checkListModel)
        {
            return await Put($"{markId}/check-list", checkListModel);
        }

        public async Task<Response<TemplateTaskModel[]>> SetCheckListFromFile(Guid markId, string fileName,
            string contentType, Stream stream)
        {
            var content = new FileContent(fileName, contentType, stream);
            var response = await _client.PostAsync($"api/marks/{markId}/check-list-from-file", content);

            return await Response.CreateValueResponse<TemplateTaskModel[]>(response);
        }

        public async Task<Response<PartMarkModel>> AddPartMark(Guid markId)
        {
            return await Post<PartMarkModel>($"{markId}/part");
        }

        public async Task<Response> DeleteLastPartMark(Guid markId)
        {
            return await Delete($"{markId}/part");
        }

        public async Task<Response> SetFormula(Guid markId, FormulaModel markFormulaModel)
        {
            return await Put($"{markId}/formula", markFormulaModel);
        }

        public async Task<Response<FormulaDataModel>> GetFormulaData(Guid markOrPartMarkId)
        {
            return await Get<FormulaDataModel>($"{markOrPartMarkId}/formula-data");
        }

        public async Task<Response> SetIsEnabledFormula(Guid markOrPartMarkId,
            IsFormulaEnabledModel isFormulaEnabledModel)
        {
            return await Put($"{markOrPartMarkId}/formula/enabled", isFormulaEnabledModel);
        }

        public async Task<Response<CheckModel>> CheckModel(Guid markId)
        {
            return await Post<CheckModel>($"{markId}/check");
        }
    }
}
