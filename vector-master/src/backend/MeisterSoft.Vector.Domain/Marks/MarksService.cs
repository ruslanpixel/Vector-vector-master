using MeisterSoft.Vector.Domain.Dtos;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Marks
{
    public sealed class MarksService
    {
        public MarkParameter AddParameter(Mark mark, IMarkParameterDto markParameterDto,
            IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            return ((IMark)mark).AddParameter(markParameterDto, availableValues);
        }

        public void UpdateParameter(Mark mark, Guid markParameterId, IMarkParameterDto markParameterDto,
            IEnumerable<KeyValuePair<string, int>> availableValues, bool resetValues)
        {
            ((IMark)mark).UpdateParameter(markParameterId, markParameterDto, availableValues, resetValues);
        }

        public void DeleteMarkParameter(Mark mark, Guid markParameterId)
        {
            ((IMark)mark).DeleteParameter(markParameterId);
        }

        public void SetEnabledToParameter(Mark mark, Guid markParameterId, bool isEnabled)
        {
            ((IMark)mark).SetEnabledToParameter(markParameterId, isEnabled);
        }

        public void SetIsEnabledToFormula(Mark mark, bool isEnabled)
        {
            ((IMark)mark).SetIsEnabledToFormula(isEnabled);
        }

        public void SetFormula(Mark mark, string formula)
        {
            ((IMark)mark).SetFormula(formula);
        }
    }
}
