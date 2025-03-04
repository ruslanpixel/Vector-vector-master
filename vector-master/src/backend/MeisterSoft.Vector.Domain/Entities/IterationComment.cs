using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class IterationComment : Entity
    {
        public Guid IterationId { get; private set; }
        public Iteration Iteration { get; private set; }

        public string Text { get; private set; }

        public int CreatedByCheckingRoleIndex { get; private set; }

        public ICollection<Attachment> Attachments { get; private set; }

        private const int UndefinedRoleIndex = -1;

        private IterationComment()
        {
        }

        public IterationComment(Iteration iteration, string text, int checkingRoleIndex)
        {
            DomainAsserts.NotNull(iteration);
            DomainAsserts.NotNull(text);

            IterationId = iteration.Id;
            Iteration = iteration;
            Text = text;
            CreatedByCheckingRoleIndex = checkingRoleIndex;
            Attachments = new List<Attachment>();
        }

        public void ChangeText(string text, Guid currentUserId)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new BadRequestException("Invalid text");

            this.Validate().Owner(currentUserId);
            this.Validate().IsNotServiceIterationComment();

            Text = text;
        }

        public Guid[] Delete(Guid currentUserId)
        {
            DomainAsserts.Included(Attachments);

            this.Validate().Owner(currentUserId);
            this.Validate().IsNotServiceIterationComment();

            IsDeleted = true;

            var attachmentsToDelete = Attachments
                .Where(a => !a.IsDeleted)
                .ToArray();

            foreach (var attachment in attachmentsToDelete)
                attachment.Delete();

            var deletedAttachmentIds = attachmentsToDelete
                .Select(a => a.Id)
                .ToArray();

            return deletedAttachmentIds;
        }

        public Attachment AddAttachment(string name, long size, string contentType, Guid currentUserId)
        {
            DomainAsserts.Included(Attachments);
            DomainAsserts.Included(Iteration);

            Iteration.Validate().IsActive();
            this.Validate().Owner(currentUserId);
            this.Validate().IsNotServiceIterationComment();

            var attachment = new Attachment(this, name, size, contentType);

            Attachments.Add(attachment);

            return attachment;
        }

        public void DeleteAttachment(Guid attachmentId, Guid currentUserId)
        {
            DomainAsserts.Included(Attachments);
            DomainAsserts.Included(Iteration);

            Iteration.Validate().IsActive();
            this.Validate().Owner(currentUserId);
            this.Validate().IsNotServiceIterationComment();

            var attachment = Attachments.FirstOrDefault(a => a.Id == attachmentId);

            if (attachment == null)
                throw new EntityNotFoundException<Attachment>(attachmentId);

            attachment.Delete();
        }

        public CheckListRole? GetCurrentCheckingRole()
        {
            if (CreatedByCheckingRoleIndex < 0)
                return null;
            return Iteration.CheckList.InspectorsOrder[CreatedByCheckingRoleIndex];
        }

        public bool IsServiceIterationComment()
        {
            if (CreatedByCheckingRoleIndex < 0)
                return true;

            return false;
        }
    }
}
