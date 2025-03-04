using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Common;
using System;
using System.Linq;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Exceptions;
using MeisterSoft.Vector.Autotests.Tools.Helpers;
using System.Threading.Tasks;
using MeisterSoft.Common.IntegrationTests;
using System.Collections.Generic;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.Enums;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders
{
    public class MarksSetUpBuilder : SetUpBuilder<MarkModel>
    {

        private int countOfPartMarks = 0;
        private string markName = string.Empty;
        private string markDescription = string.Empty;


        public MarksSetUpBuilder(ModelsStorage modelsStorage, SetUpBuilderBase parent) : base(modelsStorage, parent)
        {
        }


        public MarksSetUpBuilder New(string markName = "", string markDescription = "")
        {
            targetObjectName = string.IsNullOrEmpty(markName)
                ? GetAutoMarkTitile()
                : markName;
            newEntityGenerated = true;
            return this;
        }

        public MarksSetUpBuilder WithSubMarks(int countOfPartMarks)
        {
            if (countOfPartMarks > 10 || countOfPartMarks < 1)
            {
                throw new ArgumentException($"'{countOfPartMarks}' is invalid count of PartMarks. Should be between 1 and 10");
            }
            this.countOfPartMarks = countOfPartMarks;

            return this;
        }

        public TemplateTasksSetUpBuilder WIthTemplateTask()
        {
            TemplateTasksSetUpBuilder tasksProvider = new TemplateTasksSetUpBuilder(modelsStorage, this);
            childs.Add(tasksProvider);
            return tasksProvider;
        }

        public MarkTeamsSetupBuilder WithTeam()
        {
            MarkTeamsSetupBuilder teamsProvider = new MarkTeamsSetupBuilder(modelsStorage, this);
            childs.Add(teamsProvider);
            return teamsProvider;
        }


        public FoldersSetUpBuilder Exisiting(string markName)
        {
            targetObjectName = markName;
            newEntityGenerated = false;
            return parent as FoldersSetUpBuilder;
        }

        public FoldersSetUpBuilder Exisiting(Guid id)
        {
            this.targetObjectId = id;
            newEntityGenerated = false;
            return parent as FoldersSetUpBuilder;
        }


        public FoldersSetUpBuilder And()
        {
            return parent as FoldersSetUpBuilder;
        }


        protected override async Task<MarkModel> GetTargetObject()
        {
            if (targetObject == null)
            {
                targetObject = (newEntityGenerated)
                    ? await CreateNew()
                    : await GetExisiting();
                targetObjectId = targetObject.Id;
                targetObjectName = targetObject.Title;
            }
            return targetObject;
        }


        private async Task<MarkModel> GetExisiting()
        {
            if (targetObjectId == null)
            {
                return await GetExisiingById(targetObjectId);
            }
            else if (!string.IsNullOrEmpty(targetObjectName))
            {
                return await GetExisiingByName(targetObjectName);
            }
            else
            {
                throw new InsufficientDataException(typeof(MarkModel));
            }

        }

        private async Task<MarkModel> GetExisiingByName(string name)
        {
            IEnumerable<MarkModel> allMarks = await apiWrapper.Api.Marks
                 .GetAll()
                 .Values();
            return allMarks
                 .Where(mark => mark.Title == TargetObjectName)
                 .FirstOrDefault();
        }

        private async Task<MarkModel> GetExisiingById(Guid id)
        {
            return await apiWrapper.Api.Marks
            .GetMarkById(targetObjectId)
            .Value();
        }


        private async Task<MarkModel> CreateNew()
        {
            CreateMarkModel createModel = GetCreateModel();
            MarkModel mark = await apiWrapper.Api.Marks
            .CreateMark(createModel.FolderId.Value, createModel)
            .Value();
            modelsStorage.AddModelIdToStorage(new ModelId(mark.Id, ModelType.Mark));
            await CreatePartMarks(mark);
            
            return mark;
        }

        private CreateMarkModel GetCreateModel()
        {
            string title = targetObjectName;
            string description = (string.IsNullOrEmpty(markDescription))
            ? GetAutoMarkDescription(title)
            : markDescription;
            return new CreateMarkModel()
            {
                Title = title,
                Description = description,
                FolderId = (parent as FoldersSetUpBuilder).TargetObjectID
            };
        }

        private async Task CreatePartMark(MarkModel parentMark)
        {
           await apiWrapper.Api.Marks.AddPartMark(parentMark.Id);
        }

        private async Task CreatePartMarks(MarkModel model)
        {
            for (int i = 0; i < countOfPartMarks; i++)
            {
                await CreatePartMark(model);
                modelsStorage.AddModelIdToStorage(new ModelId(model.Id, ModelType.PartMark));
            }

        }

        private string GetAutoMarkTitile()
        {
            return $"Mark {ValuesGenerator.GetUniqueString(5)}";
        }

        private string GetAutoMarkDescription(string markName)
        {
            return $"{markName} description";
        }


    }
}
