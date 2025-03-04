using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp
{
    public class SetUpManager
    {
        private ModelsStorage modelsStorage;

        public SetUpManager(ModelsStorage modelsStorage)
        {
            this.modelsStorage = modelsStorage;
        }

        public FoldersSetUpBuilder AddFolder()
        {
            return new FoldersSetUpBuilder(modelsStorage);
        }

        public TeamsSetUpBuilder AddTeam()
        {
            return new TeamsSetUpBuilder(modelsStorage);
        }
    }
}
