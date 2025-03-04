using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Autotests.Tools.ApiWrapper;
using MeisterSoft.Vector.Autotests.Tools.Logging;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp
{
    public class ModelsStorage
    {
        private readonly Stack<ModelId> models = new Stack<ModelId>();

        private VectorApiWrapper apiWrapper => VectorApiWrapper.Instance;

        public void AddModelIdToStorage(ModelId modelToAdd)
        {
            models.Push(modelToAdd);
            LogManager.Instance.Log($"Model '{modelToAdd}'  created and added to test storage!");
        }

        public async Task ClearModels()
        {
            while(models.Any())
            {
                ModelId currentModel = models.Pop();
                if (await ModelDeleted(currentModel))
                {
                    LogManager.Instance.Log($"Model '{currentModel}' Successfully deleted!");
                }
                else
                {
                    throw new Exception($"Model '{currentModel}' could not be deleted!");
                }
            }
        }

        private async Task<bool> ModelDeleted(ModelId entityToDelete)
        {
            switch(entityToDelete.ModelType)
            {
                case (ModelType.Folder):
                    return (GetDeltingResult(await apiWrapper.Api.Folders.DeleteFolder(entityToDelete.Id)));
                case (ModelType.Mark):
                    return (GetDeltingResult(await apiWrapper.Api.Marks.DeleteMark(entityToDelete.Id)));
                case (ModelType.TemplateTask):
                    return (GetDeltingResult(await apiWrapper.Api.TemplateTasks.DeleteTemplateTask(entityToDelete.Id)));
                case (ModelType.Team):
                    return (GetDeltingResult(await apiWrapper.Api.Teams.DeleteTeam(entityToDelete.Id)));
                case (ModelType.PartMark):
                    return (GetDeltingResult(await apiWrapper.Api.Marks.DeleteLastPartMark(entityToDelete.Id)));
                default:
                    throw new Exception($"No deleting method for {entityToDelete} found!");
            }
        }

        private bool GetDeltingResult(Response apiResponse)
        {
            if(apiResponse.Code == HttpStatusCode.OK || apiResponse.Code == HttpStatusCode.NoContent)
            {
                return true;
            }
            else
            {
                LogManager.Instance.Log($"Deleting request returned with '{apiResponse.Code}' " +
                    $"code and '{apiResponse.Content}' content!");
                return false;
            }
        }

    }
}
