using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Autotests.Tools.Helpers;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.Enums;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Exceptions;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders
{
    public class TeamsSetUpBuilder : SetUpBuilder<TeamGetModel>
    {
        public TeamsSetUpBuilder(ModelsStorage modelsStorage) : base(modelsStorage)
        {
        }

        public TeamsSetUpBuilder New(string name = "")
        {
            targetObjectName = string.IsNullOrEmpty(name)
                ? GetAutoTeamName()
                : name;

            newEntityGenerated = true;

            return this;
        }
        public TeamsSetUpBuilder Exisiting(string name)
        {
            this.targetObjectName = name;
            newEntityGenerated = false;
            return this;
        }
        public TeamsSetUpBuilder Exisiting(Guid id)
        {
            this.targetObjectId = id;
            newEntityGenerated = false;
            return this;
        }

        protected async override Task<TeamGetModel> GetTargetObject()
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

        private async Task<TeamGetModel> CreateNew()
        {
            TeamGetModel result = await apiWrapper.Api.Teams
                .CreateTeam(new TeamPostModel() { Name = targetObjectName })
                .Value();

            modelsStorage.AddModelIdToStorage(new ModelId(result.Id, ModelType.Team));

            return result;

        }

        private async Task<TeamGetModel> GetExisiting()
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
                throw new InsufficientDataException(typeof(TeamGetModel));
            }

        }
        private async Task<TeamGetModel> GetExisitingByName(string name)
        {
            IEnumerable<TeamGetModel> allTeams = await apiWrapper.Api.Teams
                .GetAllTeams()
                .Values();
            return allTeams
                .Where(team => team.Name == name)
                .FirstOrDefault();
        }
        private async Task<TeamGetModel> GetExisitingByID(Guid id)
        {
            return await apiWrapper.Api.Teams
                 .GetTeamById(id)
                 .Value();
        }

        private string GetAutoTeamName()
        {
            return $"Team {ValuesGenerator.GetUniqueString(5)}";
        }


    }
}
