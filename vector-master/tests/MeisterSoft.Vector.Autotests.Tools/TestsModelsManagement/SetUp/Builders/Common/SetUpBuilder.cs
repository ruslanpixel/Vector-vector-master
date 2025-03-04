using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders.Common;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp.Builders
{
    public abstract class SetUpBuilder<T> : SetUpBuilderBase
    {
        protected T targetObject;

        protected SetUpBuilder(ModelsStorage modelsStorage) : base(modelsStorage)
        {
        }
        protected SetUpBuilder(ModelsStorage modelsStorage, SetUpBuilderBase parent) : base(modelsStorage, parent)
        {
        }

        public async Task<T> Execute()
        {
            IList<object> allObjects = await ExecuteAndGetAll();
            foreach (object item in allObjects)
            {
                T neededModel = (T)item;
                if (neededModel != null && neededModel.Equals(targetObject))
                {
                    return neededModel;
                }
            }
            throw new Exception($"'{targetObjectName}' not found in created objects!");
        }

        public async Task<IList<object>> ExecuteAndGetAll()
        {
            return await GetAllSetUpTreeObjects();
        }

        protected abstract Task<T> GetTargetObject();

        protected override async Task AddTargetObjectToCollection(IList<object> createdObjectsCollection)
        {
            T createdObject = await GetTargetObject();

            if (createdObject == null)
            {
                throw new Exception($"'{targetObjectName}' not found in created objects!");
            }

            if (!createdObjectsCollection.Contains(createdObject))
            {
                createdObjectsCollection.Add(createdObject);
            }
        }
    }
}
