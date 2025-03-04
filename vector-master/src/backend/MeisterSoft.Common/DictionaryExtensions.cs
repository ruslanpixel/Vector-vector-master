using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Common
{
    public static class DictionaryExtensions
    {
        public static void FillMissingKeys<TKey, TValue>(this Dictionary<TKey, TValue> dictionary,
            IEnumerable<TKey> allKeys, TValue defaultValueForMissingKey)
        {
            foreach (var date in allKeys)
                if (dictionary.ContainsKey(date) == false)
                    dictionary.Add(date, defaultValueForMissingKey);
        }

        public static void MutateValues<TKey, TValue>(this Dictionary<TKey, TValue> dictionary,
            Func<TValue, TValue> valueSelector)
        {
            var keys = dictionary.Keys.ToArray();
            foreach (var key in keys)
                dictionary[key] = valueSelector(dictionary[key]);
        }
    }
}
