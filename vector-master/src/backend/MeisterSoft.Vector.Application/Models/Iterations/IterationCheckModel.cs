using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Models.Iterations
{
    public class IterationCheckModel
    {
        public IterationApprovingStatus? Status { get; set; }

        public bool[] Items { get; set; }
    }
}
