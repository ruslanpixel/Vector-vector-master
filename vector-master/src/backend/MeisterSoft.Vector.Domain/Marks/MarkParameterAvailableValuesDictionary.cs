using MeisterSoft.Vector.Domain.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Marks
{
    public sealed class MarkParameterAvailableValuesDictionary
    {
        public const string UniqueKeys = "Keys must be unique.";
        public const string UniqueValues = "Values must be unique.";

        private readonly IEnumerable<KeyValuePair<string, int>> _values;

        public MarkParameterAvailableValuesDictionary(
            IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            var keys = availableValues.Select(item => item.Key);

            if (keys.Count() != keys.Distinct().Count())
                throw new BadRequestException(UniqueKeys);

            var values = availableValues.Select(item => item.Value);

            if (values.Count() != values.Distinct().Count())
                throw new BadRequestException(UniqueValues);

            _values = availableValues;
        }

        public KeyValuePair<string, int>[] GetKeyValuePairs()
        {
            return _values.ToArray();
        }
    }
}
