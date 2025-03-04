using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Teams;
using MeisterSoft.Vector.Autotests.Tools.Helpers;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Common;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Exceptions;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders
{
    public class MarkTeamsSetupBuilder : SetUpBuilder<ShortTeamModel>
    {
       private bool randomTeamNeeded = false;

        public MarkTeamsSetupBuilder(ModelsStorage modelsStorage, SetUpBuilderBase parent) : base(modelsStorage, parent)
        {
            newEntityGenerated = false;
        }

        public MarksSetUpBuilder FoundByName(string name)
        {
            targetObjectName = name;
            return parent as MarksSetUpBuilder;
        }

        public MarksSetUpBuilder FoundByID(Guid id)
        {
            targetObjectId = id;
            return parent as MarksSetUpBuilder;
        }

        public MarksSetUpBuilder Random()
        {
            randomTeamNeeded = true;
            return parent as MarksSetUpBuilder;
        }

        private async Task<ShortTeamModel> GetShortTeamModel()
        {
            Guid markId = (parent as MarksSetUpBuilder).TargetObjectID;

            ShortTeamModel[] allTeams = await GetAllShortTeamsAsync();

            ShortTeamModel neededmodel;
            if(randomTeamNeeded)
            {
                neededmodel = GetRandomTeam(allTeams);
            }
            else if (targetObjectId != Guid.Empty)
            {
                neededmodel = allTeams.Where(team => team.Id == targetObjectId).FirstOrDefault();
            }
            else if(!string.IsNullOrEmpty(targetObjectName))
            {
                neededmodel = allTeams.Where(team => team.Name == targetObjectName).FirstOrDefault();
            }
            else
            {
                throw new InsufficientDataException(typeof(ShortTeamModel));
            }
            IdModel[] idModel = new IdModel[] { new IdModel() { Id=neededmodel.Id } };

            await apiWrapper.Api.Marks.UpdateTeamsByMark(markId, idModel);

            return neededmodel;
        }

        private async Task<ShortTeamModel[]> GetAllShortTeamsAsync()
        {
            return await apiWrapper.Api.Teams
             .GetAllShortTeams()
             .Value();

        }

        protected async override Task<ShortTeamModel> GetTargetObject()
        {
            if(targetObject == null)
            {
                targetObject = await GetShortTeamModel();
                targetObjectId = targetObject.Id;
                targetObjectName = targetObject.Name;
            }
            return targetObject;
        }

        private ShortTeamModel GetRandomTeam(ShortTeamModel[] allTeams)
        {
            return allTeams[ValuesGenerator.GetRandomInt(0, allTeams.Length)];
        }
    }
}
