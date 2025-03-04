using MeisterSoft.Vector.Autotests.Tools.ApiWrapper;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Common
{
    public abstract class SetUpBuilderBase
    {
        protected string targetObjectName;

        protected Guid targetObjectId;

        protected List<SetUpBuilderBase> childs = new List<SetUpBuilderBase>();

        protected readonly SetUpBuilderBase parent;

        protected bool newEntityGenerated = false;

        protected ModelsStorage modelsStorage;

        protected SetUpBuilderBase(ModelsStorage modelsStorage)
        {
            this.modelsStorage = modelsStorage;
        }

        protected SetUpBuilderBase(ModelsStorage modelsStorage, SetUpBuilderBase parent) : this(modelsStorage)
        {
            this.parent = parent;
        }

        public string TargetObjectName => targetObjectName;

        public Guid TargetObjectID => targetObjectId;

        protected bool targetObjectNameKnown => !string.IsNullOrEmpty(targetObjectName);

        protected bool targetObjectIdKnown => targetObjectId != Guid.Empty;

        protected VectorApiWrapper apiWrapper => VectorApiWrapper.Instance;

        protected abstract Task AddTargetObjectToCollection(IList<object> createdobjectsCollection);

        protected async Task<IList<object>> GetAllSetUpTreeObjects()
        {
            IList<object> createdObjects = new List<object>();
            await GetSetUpTreeRoot().UpdateObjectsListRecursive(createdObjects);
            return createdObjects;
        }

        private async Task UpdateObjectsListRecursive(IList<object> createdObjectsCollection)
        {
           await AddTargetObjectToCollection(createdObjectsCollection);
            foreach (SetUpBuilderBase child in childs)
            {
              await child.UpdateObjectsListRecursive(createdObjectsCollection);
            }
        }

        private SetUpBuilderBase GetSetUpTreeRoot()
        {
            if(parent == null)
            {
                return this;
            }
            else
            {
                return parent.GetSetUpTreeRoot();
            }
        }



    }
}
