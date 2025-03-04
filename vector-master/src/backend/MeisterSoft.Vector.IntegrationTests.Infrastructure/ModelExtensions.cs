using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using Newtonsoft.Json;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public static class ModelExtensions
    {
        public static UpdateStageMaskModel ToUpdate(this StageMarkModel model)
        {
            var convertedModel = Convert<UpdateStageMaskModel>(model);

            return convertedModel;
        }

        public static ProjectPutModel ToUpdate(this ProjectPostModel model)
        {
            var convertedModel = Convert<ProjectPutModel>(model);
            convertedModel.CustomerContacts = new IdModel[0]; //todo: почему то на put есть проверка

            return convertedModel;
        }

        //todo: переделать на update
        public static CreateStageModel ToUpdate(this StageModel model)
        {
            var updateModel = Convert<CreateStageModel>(model);
            updateModel.IsSpecial = false;

            return updateModel;
        }

        //todo: переделать на update 
        public static CreateStageTaskModel ToUpdate(this TaskModel model)
        {
            return Convert<CreateStageTaskModel>(model);
        }

        public static UpdateMarkModel ToUpdate(this MarkModel model)
        {
            return Convert<UpdateMarkModel>(model);
        }

        public static UpdateTeamModel ToUpdate(this TeamModel model)
        {
            return Convert<UpdateTeamModel>(model);
        }

        public static UpdateMarkParameterModel ToUpdate(this MarkParameterModel model)
        {
            return Convert<UpdateMarkParameterModel>(model);
        }

        public static UpdateContactModel ToUpdate(this CreateContactModel model)
        {
            return Convert<UpdateContactModel>(model);
        }

        public static UpdateContactModel ToUpdate(this ContactModel model)
        {
            return Convert<UpdateContactModel>(model);
        }

        public static UpdateFolderModel ToUpdate(this CreateFolderModel model)
        {
            return Convert<UpdateFolderModel>(model);
        }

        public static ExpensePutModel ToUpdate(this ExpensePostModel model)
        {
            return Convert<ExpensePutModel>(model);
        }

        private static TResult Convert<TResult>(this object model)
        {
            string asString = JsonConvert.SerializeObject(model);

            return JsonConvert.DeserializeObject<TResult>(asString);
        }
    }
}
