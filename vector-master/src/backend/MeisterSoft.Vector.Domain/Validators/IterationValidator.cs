using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Domain.Validators
{
    public sealed class IterationValidator
    {
        private readonly Iteration _iteration;

        public IterationValidator(Iteration iteration)
        {
            DomainAsserts.NotNull(iteration);

            _iteration = iteration;
        }

        public void IsActive()
        {
            if (_iteration.ActiveStatus == IterationActiveStatus.Finished)
                throw new ForbiddenException("Cannot change finished iteration");
        }
    }
}
