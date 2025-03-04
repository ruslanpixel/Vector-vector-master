using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.IntegrationTests.StageMarks.ParameterValues
{
    internal class AvailableValuesContainer
    {
        private static readonly KeyValuePair<string, int> itemToChange = new KeyValuePair<string, int>("A", 5);
        private readonly IEnumerable<KeyValuePair<string, int>> origin = new List<KeyValuePair<string, int>>
            {
                itemToChange,
                new KeyValuePair<string, int>("B", 6)
            };

        public IEnumerable<KeyValuePair<string, int>> GetOrigin()
        {
            return origin.ToArray();
        }

        public IEnumerable<KeyValuePair<string, int>> WithAddedItem()
        {
            return MakeAction(availableValues => availableValues.Add(new KeyValuePair<string, int>("C", 7)));
        }

        public IEnumerable<KeyValuePair<string, int>> WithChangedItemKey()
        {
            return MakeAction(availableValues =>
               availableValues[0] = new KeyValuePair<string, int>("D", itemToChange.Value));
        }

        public IEnumerable<KeyValuePair<string, int>> WithChangedItemValue()
        {
            return MakeAction(availableValues =>
                availableValues[0] = new KeyValuePair<string, int>(itemToChange.Key, 22));
        }

        public IEnumerable<KeyValuePair<string, int>> WithChangedItemKeyAndValue()
        {
            return MakeAction(availableValues =>
               availableValues[0] = new KeyValuePair<string, int>("D", 22));
        }

        public IEnumerable<KeyValuePair<string, int>> WithDeletedItem()
        {
            return MakeAction(availableValues => availableValues.RemoveAt(0));
        }

        private IEnumerable<KeyValuePair<string, int>> MakeAction(
            Action<List<KeyValuePair<string, int>>> action)
        {
            var availableValues = origin.ToList();

            action(availableValues);

            return availableValues;
        }
    }
}
