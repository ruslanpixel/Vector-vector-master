using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborAccounting.Services
{
    public class StageIndexesTreeHelper
    {
        public List<int> GetIndexes(Guid stageId, StageIndexElementModel[] children)
        {
            return GetIndexes(stageId, children, new List<int>());
        }

        private List<int> GetIndexes(Guid stageId, StageIndexElementModel[] children, List<int> indexes)
        {
            for (int i = 0; i < children.Length; i++)
            {
                var child = children[i];

                if (child.Id == stageId)
                    return indexes.Append(i).ToList();
                
                var returnedIndexes = GetIndexes(stageId, child.Children, indexes.Append(i).ToList());

                if (returnedIndexes != null)
                    return returnedIndexes;
            }

            return null;
        }
    }
}