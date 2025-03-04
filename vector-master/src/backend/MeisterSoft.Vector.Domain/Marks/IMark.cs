using MeisterSoft.Vector.Domain.Dtos;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Domain.Marks
{
    public interface IMark
    {
        void Update(string title, string description, Guid[] teamIds);

        void Delete();

        Mark AddPartMarkToEnd();

        void DeleteLastPartMark();

        MarkParameter AddParameter(IMarkParameterDto markParameterDto,
           IEnumerable<KeyValuePair<string, int>> availableValues);

        void UpdateParameter(Guid markParameterId, IMarkParameterDto markParameterDto,
            IEnumerable<KeyValuePair<string, int>> availableValues, bool resetValues);

        void DeleteParameter(Guid markParameterId);

        void SetEnabledToParameter(Guid markParameterId, bool isEnabled);

        void SetIsEnabledToFormula(bool isEnabled);

        void SetFormula(string formula);
    }
}
