using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Domain.Dtos
{
    public interface IMarkParameterDto
    {
        string Name { get; }

        string Description { get; }

        string Unit { get; }

        MarkParameterType Type { get; }

        string VariableName { get; }
    }
}
