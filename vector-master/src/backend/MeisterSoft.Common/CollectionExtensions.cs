using System;
using System.Collections.Generic;

namespace MeisterSoft.Common
{
    public static class CollectionExtensions
    {
        public static void AddIfNotNull<T>(this ICollection<T> collection, T element) where T : class
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            if (element != null)
                collection.Add(element);
        }

        public static void AddIfNotNull<T>(this ICollection<T> collection, params T[] elements) where T : class
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            foreach (var element in elements)
            {
                if (element != null)
                    collection.Add(element);
            }
        }

        public static void AddIfNotNull<T>(this ICollection<T> collection, IEnumerable<T> elements) where T : class
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            foreach (var element in elements)
            {
                if (element != null)
                    collection.Add(element);
            }
        }
    }
}
