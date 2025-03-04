using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Common.Extensions
{
    public static class CustomLinqExtensions
    {
        public static bool NotAny<TSource>(this IEnumerable<TSource> source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            return !source.Any();
        }

        public static bool NotAny<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (predicate == null)
                return NotAny(source);

            return !source.Any(predicate);
        }

        public static async Task<IEnumerable<TResult>> SelectAsync<T, TResult>(this IEnumerable<T> range, Func<T, Task<TResult>> func)
        {
            if (range == null)
                throw new ArgumentNullException(nameof(range));

            if (func == null)
                throw new ArgumentNullException(nameof(func));

            List<TResult> result = new List<TResult>();

            foreach (T c in range)
                result.Add(await func(c));

            return result;
        }
    }
}
