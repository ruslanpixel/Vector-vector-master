using MeisterSoft.Vector.Application.Models.Attachments;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Linq;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.IterationComments
{
    [Obfuscation(Exclude = true)]
    public class IterationCommentModel
    {
        public Guid Id { get; set; }

        public Guid IterationId { get; set; }

        public string Text { get; set; }

        public Guid CreatedById { get; set; }

        public CheckListRole? CreatedByCheckingRole { get; set; }

        public AttachmentModel[] Attachments { get; set; }

        public bool isService { get; set; }

        public IterationCommentModel()
        {
        }

        public IterationCommentModel(IterationComment comment)
        {
            Id = comment.Id;
            IterationId = comment.Id;
            Text = comment.Text;
            CreatedById = comment.CreatedById;
            CreatedByCheckingRole = comment.GetCurrentCheckingRole();
            Attachments = comment.Attachments
                .Where(a => !a.IsDeleted)
                .Select(a => new AttachmentModel(a))
                .ToArray();
            isService = comment.IsServiceIterationComment();
        }
    }
}