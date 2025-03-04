using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkParameterValueValidator
    {
        private readonly MarkParameterType _markParameterType;
        private readonly KeyValuePair<string, int>[] _keyValuePairs;
        private readonly bool _isEnabled;

        public StageMarkParameterValueValidator(
            MarkParameterType type,
            KeyValuePair<string, int>[] keyValuePairs,
            bool isEnabled)
        {
            if (type == MarkParameterType.Dictionary && keyValuePairs == null)
                throw new ArgumentException();

            _markParameterType = type;
            _keyValuePairs = keyValuePairs;
            _isEnabled = isEnabled;
        }

        public bool IsValid(int? value)
        {
            if (_isEnabled)
            {
                if (value.HasValue == false)
                    return false;

                return ValidateValue(value.Value);
            }

            if (value.HasValue == false)
                return true;

            return ValidateValue(value.Value);
        }

        private bool ValidateValue(int value)
        {
            switch (_markParameterType)
            {
                case MarkParameterType.Number:
                    return true;
                case MarkParameterType.Dictionary:
                    return _keyValuePairs.Select(kvp => kvp.Value).Contains(value);
                default:
                    throw new ArgumentException();
            }
        }
    }
}
