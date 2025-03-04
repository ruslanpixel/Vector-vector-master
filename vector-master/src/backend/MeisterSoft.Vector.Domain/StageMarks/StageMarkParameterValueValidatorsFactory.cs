using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkParameterValueValidatorsFactory
    {
        private readonly IMarkParametersRepository _markParametersRepository;

        public StageMarkParameterValueValidatorsFactory(IMarkParametersRepository markParametersRepository)
        {
            _markParametersRepository = markParametersRepository;
        }

        public async Task<IReadOnlyDictionary<Guid, StageMarkParameterValueValidator>>
            GetStageMarkParameterValueValidators(Guid markId)
        {
            var markParameterProjections = await _markParametersRepository.GetMarkParametersByMark(markId,
                markParameter => new MarkParameterProjection
                {
                    MarkParameterId = markParameter.Id,
                    Type = markParameter.Type,
                    IsEnabled = markParameter.IsEnabled,
                    AvailableValues = markParameter.AvailableValues,
                });

            return markParameterProjections.ToDictionary(
                markParameterProjection => markParameterProjection.MarkParameterId,
                markParameterProjection => CreateValidator(markParameterProjection));
        }

        private StageMarkParameterValueValidator CreateValidator(MarkParameterProjection markParameterProjection)
        {
            return new StageMarkParameterValueValidator(
                    markParameterProjection.Type,
                    markParameterProjection.AvailableValues?.ToArray(),
                    markParameterProjection.IsEnabled);
        }

        [Obfuscation(Exclude = true)]
        private class MarkParameterProjection
        {
            public Guid MarkParameterId { get; set; }

            public MarkParameterType Type { get; set; }

            public bool IsEnabled { get; set; }

            public ICollection<KeyValuePair<string, int>> AvailableValues { get; set; }
        }
    }
}
