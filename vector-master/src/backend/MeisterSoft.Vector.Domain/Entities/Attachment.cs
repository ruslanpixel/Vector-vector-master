using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class Attachment : Entity
    {
        public string Name { get; private set; }

        public long Size { get; private set; }

        public string ContentType { get; private set; }

        public Guid IterationCommentId { get; private set; }
        public IterationComment IterationComment { get; private set; }

        private Attachment()
        {

        }

        public Attachment(IterationComment iterationComment, string name, long size, string contentType)
        {
            IterationComment = iterationComment;
            IterationCommentId = iterationComment.Id;

            Name = name;
            Size = size;
            ContentType = contentType;
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
