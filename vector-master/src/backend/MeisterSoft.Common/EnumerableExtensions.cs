using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Common
{
    public static class EnumerableExtensions
    {
        //todo: возможно как то обобщить эти 2 метода
        public static IEnumerable<TResult> MapAsTree<T, TResult>(this IEnumerable<T> entites,
              Func<T, TResult> map,
              Func<T, IEnumerable<T>> childrenSelector,
              Action<TResult, IEnumerable<TResult>> resultChildrenSetter,
              Func<IEnumerable<TResult>, IEnumerable<TResult>> orderByApplicator = null)
        {
            ICollection<TResult> results = new List<TResult>();

            if (entites == null)
                return results;

            foreach (T entity in entites)
            {
                TResult result = map(entity);

                if (childrenSelector(entity) != null)
                    resultChildrenSetter(result, MapAsTree(childrenSelector(entity), map, childrenSelector,
                        resultChildrenSetter, orderByApplicator));

                results.Add(result);
            }

            if (orderByApplicator != null)
                return orderByApplicator(results);

            return results;
        }

        public static async Task<IEnumerable<TResult>> MapAsTreeAsync<T, TResult>(this IEnumerable<T> entites,
             Func<T, Task<TResult>> map,
             Func<T, IEnumerable<T>> childrenSelector,
             Action<TResult, IEnumerable<TResult>> resultChildrenSetter,
             Func<IEnumerable<TResult>, IEnumerable<TResult>> orderByApplicator = null)
        {
            ICollection<TResult> results = new List<TResult>();

            if (entites == null)
                return results;

            foreach (T entity in entites)
            {
                TResult result = await map(entity);

                if (childrenSelector(entity) != null)
                    resultChildrenSetter(result, await MapAsTreeAsync(childrenSelector(entity), map, childrenSelector,
                        resultChildrenSetter, orderByApplicator));

                results.Add(result);
            }

            if (orderByApplicator != null)
                return orderByApplicator(results);

            return results;
        }

        public static bool HasDublicates<T>(this IEnumerable<T> items) where T : IEquatable<T>
        {
            return items.Distinct().Count() != items.Count();
        }

        public static IEnumerable<TResult> GetBreadCrumbs<T, TResult>(this IEnumerable<T> items,
            Guid firstId,
            Func<T, Guid> idSelector,
            Func<T, Guid?> parentIdSelector,
            Func<T, TResult> resultSelector)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            if (idSelector == null)
                throw new ArgumentNullException(nameof(idSelector));

            if (parentIdSelector == null)
                throw new ArgumentNullException(nameof(parentIdSelector));

            if (resultSelector == null)
                throw new ArgumentNullException(nameof(resultSelector));

            var path = new List<TResult>();

            var currentItem = items.FirstOrDefault(item => idSelector(item) == firstId);

            while (currentItem != null)
            {
                path.Add(resultSelector(currentItem));
                currentItem = items.FirstOrDefault(item => idSelector(item) == parentIdSelector(currentItem));
            }

            return path;
        }

        public static bool NotNullAndHasValues<T>(this IEnumerable<T> source)
        {
            return source != null && source.Count() > 0;
        }

        public static bool ContainsAll<T>(this IEnumerable<T> source, IEnumerable<T> values)
        {
            foreach (var value in values)
            {
                if (source.Contains(value) == false)
                    return false;
            }

            return true;
        }
    }
}
