using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Vector.Domain.Validators;
using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class Iteration : Entity
    {
        public Guid TaskId { get; private set; }
        public StageTask Task { get; private set; }

        public ICollection<IterationComment> Comments { get; private set; }

        public IterationActiveStatus ActiveStatus { get; private set; }

        public CheckList CheckList { get; private set; }

        public IterationCheck[] Checks { get; private set; }

        public DateTime StartDate { get; private set; }

        public DateTime? EndDate { get; private set; }

        private Iteration()
        {
        }

        public Iteration(StageTask task, CheckList checkList)
        {
            DomainAsserts.NotNull(task);
            DomainAsserts.NotNull(checkList);

            Task = task;
            TaskId = task.Id;
            Comments = new List<IterationComment>();
            ActiveStatus = IterationActiveStatus.Actived;

            CheckList = checkList; //todo: копировать

            Checks = CreateChecksBasedOnCheckList(checkList);

            StartDate = DateTime.UtcNow;
            EndDate = null;

            AddDomainEvent(new NewTaskToReviewEvent(
                taskId: task.Id,
                iterationId: Id,
                checkingRole: CheckList.GetFirstCheckingRole(),
                date: DateTimeOffset.UtcNow));
        }

        public void SetCheckListItem(User user, int index, bool value)
        {
            DomainAsserts.NotNull(user);

            ValidateThisIsActiveIteration();

            if (CheckList.ItemIndexInRange(index) == false)
                throw new BadRequestException("Index out of range");

            if (ContainsCurrentCheckingRole(user) == false)
                throw new BadRequestException("Current checking role not contains in current user");

            if (ItemMayBeSet(index) == false)
                throw new BadRequestException("This item of CheckList disabled to set current role");

            SetCheck(index, value);
        }

        public bool SetApprovingStatus(User currentUser, IterationApprovingStatus approvingStatus)
        {
            DomainAsserts.NotNull(currentUser);
            DomainAsserts.EnumDefined(approvingStatus);

            ValidateThisIsActiveIteration();

            if (ContainsCurrentCheckingRole(currentUser) == false)
                throw new BadRequestException("Current checking role not contains in current user");

            bool allChecksSet = AllRequiredChecksAreSet();
            bool hasComments = HasCommentsByCurrentCheckingRole();
            bool hasRequiredChecksForSet = HasRequiredChecksForSet();

            if (approvingStatus == IterationApprovingStatus.Approve)
            {
                if (allChecksSet == false && hasRequiredChecksForSet)
                    throw new BadRequestException("Cannot approve iteration, because not all checks are set");

                if (hasComments)
                    throw new BadRequestException("Cannot approve iteration, because has comments");
            }

            if (approvingStatus == IterationApprovingStatus.Decline)
            {
                if (allChecksSet && hasRequiredChecksForSet)
                    throw new BadRequestException("Cannot decline iteration, because all checks are set");

                if (hasComments == false)
                    throw new BadRequestException("Cannot decline iteration, because has not comments");
            }

            CheckListRole currentCheckingRole = GetCurrentCheckingRole().Value;
            int currentCheckingRoleIndex = GetCurrentCheckingRoleIndex();

            SetApprovingStatus(approvingStatus);

            bool isLastCheckingRole = CheckList.IsLast(currentCheckingRole);

            if (isLastCheckingRole)
            {
                ActiveStatus = IterationActiveStatus.Finished;
                EndDate = DateTime.UtcNow;
            }

            if (isLastCheckingRole == false)
            {
                AddDomainEvent(new NewTaskToReviewEvent(
                    taskId: TaskId,
                    iterationId: Id,
                    checkingRole: GetNextAfterCurrentCheckingRole(currentCheckingRoleIndex),
                    date: DateTimeOffset.UtcNow));
            }

            return isLastCheckingRole;
        }

        public IterationComment AddComment(string text)
        {
            DomainAsserts.Included(Comments);

            ValidateThisIsActiveIteration();

            int checkingRoleIndex = GetCurrentCheckingRoleIndex();
            var comment = new IterationComment(this, text, checkingRoleIndex);
            Comments.Add(comment);

            return comment;
        }

        public void ChangeCommentText(Guid iterationCommentId, string text, Guid currentUserId)
        {
            DomainAsserts.Included(Comments);

            ValidateThisIsActiveIteration();

            var comment = Comments.First(c => c.Id == iterationCommentId);

            comment.ChangeText(text, currentUserId);
        }

        public Guid[] DeleteComment(Guid iterationCommentId, Guid currentUserId)
        {
            DomainAsserts.Included(Comments);

            ValidateThisIsActiveIteration();

            var comment = Comments.First(c => c.Id == iterationCommentId);

            var deletedAttachmentIds = comment.Delete(currentUserId);

            return deletedAttachmentIds;
        }

        private CheckListRole GetNextAfterCurrentCheckingRole(int currentCheckingRoleIndex)
        {
            if (currentCheckingRoleIndex == -1)
                throw new Exception(); // не должен вызыватся 

            int nextAfterCurrentCheckingRoleIndex = currentCheckingRoleIndex + 1;

            if (nextAfterCurrentCheckingRoleIndex > CheckList.InspectorsOrder.Length - 1)
                throw new Exception(); // не должен вызыватся 

            return CheckList.InspectorsOrder[nextAfterCurrentCheckingRoleIndex];
        }

        public CheckListRole? GetCurrentCheckingRole()
        {
            int currentCheckingRoleIndex = GetCurrentCheckingRoleIndex();

            if (currentCheckingRoleIndex == -1)
                return null; // так как инерация уже завершена

            return CheckList.InspectorsOrder[currentCheckingRoleIndex];
        }

        private int GetCurrentCheckingRoleIndex()
        {
            var firstNullStatus = Checks
                .Select((c, i) => new {CheckingRole = c, Index = i})
                .FirstOrDefault(a => a.CheckingRole.Status == null);

            if (firstNullStatus == null)
                return -1;

            return firstNullStatus.Index;
        }

        private bool HasCommentsByCurrentCheckingRole()
        {
            DomainAsserts.Included(Comments);

            int currentCheckingRoleIndex = GetCurrentCheckingRoleIndex();

            return Comments
                .Where(c => !c.IsDeleted)
                .Any(c => c.CreatedByCheckingRoleIndex == currentCheckingRoleIndex);
        }

        private void ValidateThisIsActiveIteration()
        {
            if (ActiveStatus == IterationActiveStatus.Finished)
                throw new ForbiddenException("Cannot change finished iteration");
        }

        private bool ContainsCurrentCheckingRole(User user)
        {
            CheckListRole currentCheckingRole = GetCurrentCheckingRole().Value;

            if (currentCheckingRole == CheckListRole.Teamleader && user.IsTeamleader())
                return true;

            if (currentCheckingRole == CheckListRole.ProjectManager && user.IsProjectManager())
                return true;

            return false;
        }

        private bool ItemMayBeSet(int itemIndex)
        {
            return CheckList.MayBeSet(itemIndex, GetCurrentCheckingRole().Value);
        }

        private void SetCheck(int index, bool value)
        {
            CheckListRole currentCheckingRole = GetCurrentCheckingRole().Value;
            int checkingRoleIndex = CheckList.GetIndexByRole(currentCheckingRole);

            Checks[checkingRoleIndex].Items[index] = value;
        }

        private void SetApprovingStatus(IterationApprovingStatus approvingStatus)
        {
            CheckListRole currentCheckingRole = GetCurrentCheckingRole().Value;
            int checkingRoleIndex = CheckList.GetIndexByRole(currentCheckingRole);

            // Copy
            Checks = Checks
                .Select(c => new IterationCheck()
                {
                    Items = c.Items
                        .Select(i => i)
                        .ToArray(),
                    Status = c.Status
                })
                .ToArray();

            Checks[checkingRoleIndex].Status = approvingStatus;
        }

        private bool AllRequiredChecksAreSet()
        {
            CheckListRole currentCheckingRole = GetCurrentCheckingRole().Value;
            int checkingRoleIndex = CheckList.GetIndexByRole(currentCheckingRole);

            var requireChecksColumn = CheckList.Items
                .Select(item => item.Inspectors[checkingRoleIndex])
                .ToArray();

            var checksColumn = Checks[checkingRoleIndex].Items.ToArray();

            for (int i = 0; i < checksColumn.Length; i++)
            {
                if (requireChecksColumn[i] && checksColumn[i] == false)
                    return false;
            }

            return true;
        }

        private bool HasRequiredChecksForSet()
        {
            CheckListRole currentCheckingRole = GetCurrentCheckingRole().Value;
            int checkingRoleIndex = CheckList.GetIndexByRole(currentCheckingRole);

            var requireChecksColumn = CheckList.Items
                .Select(item => item.Inspectors[checkingRoleIndex])
                .ToArray();

            int checksCount = requireChecksColumn.Count(check => check);

            return checksCount > 0;
        }

        private static IterationCheck[] CreateChecksBasedOnCheckList(CheckList checkList)
        {
            var checks = new IterationCheck[checkList.InspectorsOrder.Length];

            for (int i = 0; i < checks.Length; i++)
            {
                checks[i] = new IterationCheck
                {
                    Status = null,
                    Items = new bool[checkList.Items.Length]
                };
            }

            return checks;
        }
    }
}
