using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Validators
{
    public sealed class MarkParameterValidator
    {
        public const string EmptyDictionaryContent
            = "For type=Dictionary availableValues should not be empty";
        public const string InvalidDictionaryContent
            = "For type=Dictionary availableValues should not be null";
        public const string InvalidNumberContent
            = "For type=Number availableValues must be null";

        private readonly MarkParameter _markParameter;

        public MarkParameterValidator(MarkParameter markParameter)
        {
            _markParameter = markParameter;
        }

        public void NewAvailableValuesNull(IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            if (availableValues != null)
                throw new BadRequestException(InvalidNumberContent);
        }

        public void NewAvailableValuesNotNull(IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            if (availableValues == null)
                throw new BadRequestException(InvalidDictionaryContent);
        }

        public void NewAvailableValuesNotEmpty(IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            if (availableValues.NotAny())
                throw new BadRequestException(EmptyDictionaryContent);
        }
    }
}
