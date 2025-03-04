using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.PartMarks;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class MarksClientExtensions
    {
        public static async Task<Response<MarkModel>> CreateMark(this MarksClient marksClient, Guid folderId)
        {
            CreateMarkModel mark = ModelFactory.Create<CreateMarkModel>();

            mark.FolderId = folderId;

            return await marksClient.CreateMark(folderId, mark);
        }

        public static async Task<Response<MarkModel>> CreateMark(this MarksClient marksClient, FolderModel folder, Guid[] teamIds = null)
        {
            CreateMarkModel mark = ModelFactory.Create<CreateMarkModel>();

            mark.FolderId = folder.Id;
            mark.TeamIds = teamIds;

            return await marksClient.CreateMark(folder.Id, mark);
        }

        public static async Task<Response<TemplateTaskModel[]>> CreateTemplateTasksFromFile(
            this MarksClient marksClient, Guid markId, TestFileData testFileData)
        {
            return await marksClient.CreateTemplateTasksFromFile(markId, testFileData.FileName,
                testFileData.ContentType, testFileData.GetStream());
        }

        public static async Task<Response> UpdateTeamsByMark(this MarksClient marksClient, Guid markId, Guid[] teamIds)
        {
            var mark = await marksClient.GetMarkById(markId).Value();

            var markToUpdate = mark.ToUpdate();

            markToUpdate.TeamIds = teamIds.ToArray();

            return await marksClient.UpdateMark(markId, markToUpdate);
        }

        public static async Task<Response<PartMarkModel>> AddPartMark(this MarksClient marksClient, MarkModel mark)
        {
            return await marksClient.AddPartMark(mark.Id);
        }

        public static async Task<CheckListModel> GetCheckList(this MarksClient marksClient, Guid markId)
        {
            var mark = await marksClient.GetMarkById(markId).Value();

            return mark.CheckList;
        }

        public static async Task<Guid[]> GetTeamsByMark(this MarksClient marksClient, Guid markId)
        {
            var mark = await marksClient.GetMarkById(markId).Value();

            return mark.TeamIds.ToArray();
        }

        public static async Task<Guid[]> GetOrderByMark(this MarksClient marksClient, Guid markId)
        {
            var mark = await marksClient.GetMarkById(markId).Value();

            return mark.TemplateTasksOrder;
        }

        public static async Task<TemplateTaskModel[]> GetAllTemplateTasks(this MarksClient marksClient, Guid markId)
        {
            var mark = await marksClient.GetMarkById(markId).Value();

            return mark.TemplateTasks;
        }

        public static async Task<Response> SetFormula(this MarksClient marksClient, Guid markId, string formula)
        {
            FormulaModel markFormulaModel = new FormulaModel
            {
                Formula = formula,
            };

            return await marksClient.SetFormula(markId, markFormulaModel);
        }

        public static async Task<Response> SetIsEnabledFormula(this MarksClient marksClient, Guid markId, bool isEnabled)
        {
            var markFormulaModel = new IsFormulaEnabledModel
            {
                IsEnabled = isEnabled
            };

            return await marksClient.SetIsEnabledFormula(markId, markFormulaModel);
        }

        public static async Task<Response<FormulaDataModel>> GetFormulaData(this MarksClient marksClient, MarkModel mark)
        {
            return await marksClient.GetFormulaData(mark.Id);
        }

    }
}
