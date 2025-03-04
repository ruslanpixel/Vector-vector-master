using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Autotests.Tools.Helpers;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.Enums;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Common;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Exceptions;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders
{
    public class TemplateTasksSetUpBuilder : SetUpBuilder<TemplateTaskModel>
    {

        private decimal completionPercentage = 0;

        private decimal manHours = 0;
        public TemplateTasksSetUpBuilder(ModelsStorage modelsStorage, SetUpBuilderBase parent) : base(modelsStorage, parent)
        {
        }

        private Guid ParentMarkId => (parent as MarksSetUpBuilder).TargetObjectID;


        public TemplateTasksSetUpBuilder New(string name = "")
        {
            targetObjectName = name;
            newEntityGenerated = true;
            return this;
        }

        public TemplateTasksSetUpBuilder WithCompletePercentageSet(decimal completionPercentage)
        {
            this.completionPercentage = completionPercentage;
            newEntityGenerated = true;
            return this;
        }

        public TemplateTasksSetUpBuilder WithManHoursSetSet(decimal manHours)
        {
            this.manHours = manHours;
            newEntityGenerated = true;
            return this;
        }


        public MarksSetUpBuilder Exisiting(string name)
        {
            targetObjectName = name;
            return And();
        }

        public MarksSetUpBuilder Exisiting(Guid id)
        {
            this.targetObjectId = id;
            return And();
        }

        public MarksSetUpBuilder And()
        {
            return parent as MarksSetUpBuilder;
        }

        protected async override Task<TemplateTaskModel> GetTargetObject()
        {
            if (targetObject == null)
            {
                targetObject = (newEntityGenerated)
                    ? await CreateNew()
                    : await GetExisiting();
                targetObjectId = targetObject.Id;
                targetObjectName = targetObject.Name;
            }
            return targetObject;
        }

        private async Task<TemplateTaskModel> GetExisiting()
        {
            if (targetObjectIdKnown)
            {
                return await GetExisitingByID(targetObjectId);
            }
            else if (targetObjectNameKnown)
            {
                return await GetExisitingByName(targetObjectName);
            }
            else
            {
                throw new InsufficientDataException(typeof(TemplateTaskModel));
            }

        }
        private async Task<TemplateTaskModel> GetExisitingByID(Guid id)
        {
            return await apiWrapper.Api.TemplateTasks
             .GetTemplateTaskById(id)
             .Value();
        }

        private async Task<TemplateTaskModel> GetExisitingByName(string name)
        {
            IEnumerable<TemplateTaskModel> allTemplateTasks = await apiWrapper.Api.Marks
                    .GetAllTemplateTasks(parent.TargetObjectID)
                    .Values();

            return allTemplateTasks
                    .Where(task => task.Name == targetObjectName)
                    .FirstOrDefault();
        }

        private async Task<TemplateTaskModel> CreateNew()
        {
            TemplateTaskModel result = await apiWrapper.Api.TemplateTasks
            .CreateTemplateTask(GetCreateModel())
            .Value();

            modelsStorage.AddModelIdToStorage(new ModelId(result.Id, ModelType.TemplateTask));

            return result;
        }
        private CreateTemplateTaskModel GetCreateModel()
        {
            return new CreateTemplateTaskModel()
            {
                MarkId = ParentMarkId,
                Name = (string.IsNullOrEmpty(targetObjectName))
                ? GetAutoTaskName()
                : targetObjectName,
                CompletionPercentage = completionPercentage,
                ManHours = manHours
            };
        }


        private string GetAutoTaskName()
        {
            return $"Template task {ValuesGenerator.GetUniqueString(5)}";
        }


    }
}
