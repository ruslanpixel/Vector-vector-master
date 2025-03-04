using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp
{
    public struct ModelId
    {
        public ModelId(Guid id, ModelType modelType)
        {
            Id = id;
            ModelType = modelType;
        }

        public Guid Id { get; }
        public ModelType ModelType { get; }

        public override string ToString()
        {
            return $"{ModelType}: '{Id}'";
        }
    }
}
