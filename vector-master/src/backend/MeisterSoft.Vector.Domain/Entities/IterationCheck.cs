using System.Reflection;

namespace MeisterSoft.Vector.Domain.Entities
{
    [Obfuscation(Exclude = true)]
    public class IterationCheck
    {
        public IterationApprovingStatus? Status { get; set; }

        public bool[] Items { get; set; }
    }
}
