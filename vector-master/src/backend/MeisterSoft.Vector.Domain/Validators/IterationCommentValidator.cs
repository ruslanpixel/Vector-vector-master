using System;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Domain.Validators
{
    public sealed class IterationCommentValidator
    {
        private IterationComment _iterationComment;

        public IterationCommentValidator(IterationComment iterationComment)
        {
            DomainAsserts.NotNull(iterationComment);

            _iterationComment = iterationComment;
        }

        public void Owner(Guid currentUserId)
        {
            if (_iterationComment.CreatedById != currentUserId)
                throw new ForbiddenException("You can only edit your comments");
        }

        public void IsNotServiceIterationComment()
        {
            bool isServiceIterationComment = _iterationComment.IsServiceIterationComment();
            if (isServiceIterationComment)
                throw new BadRequestException("Could not change service iteration comment!");
        }
    }
}