using System;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Models.Attachments
{
    public class AttachmentModel
    {
        public Guid Id { get; set; }

        public Guid IterationCommentId { get; set; }

        public string Name { get; set; }

        public long Size { get; set; }

        public string ContentType { get; set; }

        public AttachmentModel()
        {

        }

        public AttachmentModel(Attachment attachment)
        {
            Id = attachment.Id;
            IterationCommentId = attachment.IterationCommentId;
            Name = attachment.Name;
            Size = attachment.Size;
            ContentType = attachment.ContentType;
        }
    }
}
