using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class StageTask : Entity, IEntityWithPeriod, IWithPeriod
    {
        public const string CannotDeleteNonEmptyTask = "Cannot delete non-empty task";

        //todo: довыностить Validations
        private readonly IReadOnlyCollection<(UserTaskStatus currentStatus, UserTaskStatus newStatus)>
            stageTaskValidStatusTransmissions = new List<(UserTaskStatus currentStatus, UserTaskStatus newStatus)>()
            {
                (UserTaskStatus.New, UserTaskStatus.InProgress),
                (UserTaskStatus.InProgress, UserTaskStatus.Done),
                (UserTaskStatus.InProgress, UserTaskStatus.Paused),
                (UserTaskStatus.Paused, UserTaskStatus.InProgress)
            };

        private readonly IReadOnlyCollection<(UserTaskStatus currentStatus, UserTaskStatus newStatus)>
            markTaskValidStatusTransmissions = new List<(UserTaskStatus currentStatus, UserTaskStatus newStatus)>()
            {
                (UserTaskStatus.New, UserTaskStatus.InProgress),
                (UserTaskStatus.InProgress, UserTaskStatus.InReview),
                (UserTaskStatus.InProgress, UserTaskStatus.Paused),
                (UserTaskStatus.Paused, UserTaskStatus.InProgress),
                (UserTaskStatus.InReview, UserTaskStatus.Decline),
                (UserTaskStatus.Decline, UserTaskStatus.InReview),
                (UserTaskStatus.InReview, UserTaskStatus.Done),
                (UserTaskStatus.InProgress, UserTaskStatus.Done),
                (UserTaskStatus.Done, UserTaskStatus.InProgress)
            };

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [Obsolete]
        public ICollection<UserTaskRelation> UserTaskRelations { get; set; }

        public ICollection<UserTask> UserTasks { get; set; }

        [Obsolete]
        public Guid? StageId { get; set; }
        [Obsolete]
        public Stage Stage { get; set; }

        public Guid? StageMarkId { get; set; }
        public StageMark StageMark { get; set; }

        public UserTask GetActivePerformer()
        {
            this.Included(e => e.UserTasks);

            return UserTasks
             .FirstOrDefault(ut => !ut.IsDeleted && !ut.IsDetached);
        }

        [Obsolete]
        public ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();

        public Guid? TemplateTaskId { get; set; }
        public TemplateTask TemplateTask { get; set; }

        [Obsolete]
        public bool IsService { get; set; }

        public string ShortName { get; set; }

        public ICollection<Iteration> Iterations { get; set; }

        public void SetApprovingStatus(Guid iterationId, User currentUser, IterationApprovingStatus approvingStatus)
        {
            DomainAsserts.Included(Iterations);

            var iteration = Iterations
                .First(i => i.Id == iterationId);

            bool isLastInspector = iteration.SetApprovingStatus(currentUser, approvingStatus);

            if (isLastInspector)
            {
                IterationApprovingStatus aggregateApprovingStatus = IterationApprovingStatus.Decline;

                if (iteration.Checks.All(c => c.Status == IterationApprovingStatus.Approve))
                    aggregateApprovingStatus = IterationApprovingStatus.Approve;

                UserTaskStatus newUserTaskStatus = default(UserTaskStatus);
                switch (aggregateApprovingStatus)
                {
                    case IterationApprovingStatus.Approve:
                        newUserTaskStatus = UserTaskStatus.Done;
                        break;
                    case IterationApprovingStatus.Decline:
                        newUserTaskStatus = UserTaskStatus.Decline;
                        break;
                }

                var userTasksByTask = UserTasks
                    .Where(ut => !ut.IsDeleted)
                    .Where(ut => !ut.IsDetached)
                    .ToArray();

                foreach (UserTask userTask in userTasksByTask)
                    userTask.ChangeStatus(newUserTaskStatus, message: null, isAutoChange: true);
            }
        }

        public Period GetPeriod()
        {
            return new Period()
            {
                Start = StartDate,
                End = EndDate
            };
        }

        public void Delete()
        {
            DomainAsserts.Included(UserTasks);

            if (HasUserTasks(userTask => !userTask.IsDeleted))
                throw new BadRequestException(CannotDeleteNonEmptyTask);

            this.Validate().HasAggregateStatus(UserTaskStatus.New);

            IsDeleted = true;

            var userTasks = UserTasks
                .Where(ut => !ut.IsDeleted);

            foreach (var userTask in userTasks)
                userTask.Delete();
        }

        public UserTaskStatus GetAggregateStatus()
        {
            this.Included(e => e.UserTasks);

            return UserTasks
                .Where(ut => !ut.IsDeleted && !ut.IsDetached)
                .Select(ut => ut.Status)
                .GetAggregateStatus();
        }

        public bool IsStageTask()
        {
            return StageId != null;
        }

        public Guid AttachUser(Guid userId, Guid currentUserId, Guid? teamId)
        {
            if (IsServiceTask() == false && HasUserTasks(userTasks =>
                    !userTasks.IsDeleted && !userTasks.IsDetached && userTasks.Status != UserTaskStatus.Done))
                throw new BadRequestException("Cannot attach more than one user!");

            if (IsServiceTask() == false && teamId == null)
                throw new BadRequestException("TeamId must be set to MarkTask");

            if (UserAttached(userId, out Guid? userTaskId))
                return userTaskId.Value;

            return UserAttachment(userId, currentUserId, teamId);
        }

        public void ChangeAttachedUser(Guid userId, Guid currentUserId, Guid? teamId)
        {
            this.Validate().UserTaskHasPausedStatus();
            this.Validate().IsNotServiceTask();
            this.Validate().IsNotOldUser(userId);

            if (teamId == null)
                throw new BadRequestException("TeamId must be set to MarkTask");

            var oldUserTask = UserTasks.First(a => a.Status == UserTaskStatus.Paused);
            Guid oldUserTaskId = oldUserTask.Id;
            Guid userIdWithPausedStatus = oldUserTask.UserId;
            Guid oldPerformerId = userIdWithPausedStatus;

            ChangeUserTaskStatus(
                userIdWithPausedStatus,
                UserTaskStatus.Done,
                message: null,
                validateStatusChange: false);
            var userTask = GetExistingUserTaskOrThrowException(userIdWithPausedStatus, withIsDetached: false);

            userTask.IsDetached = true;
            userTask.RemoveFuturePlannedTime();

            Guid newUserTaskId = UserAttachment(userId, currentUserId, teamId, publishEvents: false);

            AddDomainEvent(new UserChangedOnTaskEvent(
                markTaskId: Id,
                oldPerformerId: oldPerformerId,
                newPerformerId: userId,
                oldUserTaskId: oldUserTaskId,
                newUserTaskId: newUserTaskId));
        }

        public void ChangeUserTaskStatus(Guid userId, UserTaskStatus newStatus, string message,
            bool validateStatusChange = true) //TODO:Убрать бульку
        {
            this.Validate().IsNotServiceTask();

            var userTask = GetExistingUserTaskOrThrowException(userId, withIsDetached: false);
            var oldStatus = userTask.Status;

            if (validateStatusChange)
            {
                if (IsStatusTransmissionsNeededMessage(oldStatus, newStatus))
                {
                    if (string.IsNullOrWhiteSpace(message))
                        throw new BadRequestException("Message must be set");
                }

                ValidateStatusChange(oldStatus, newStatus);
            }

            userTask.ChangeStatus(newStatus, message, isAutoChange: false);

            if (IsMarkTask())
            {
                if (oldStatus == UserTaskStatus.Decline && GetAggregateStatus() == UserTaskStatus.InReview)
                    AddIteration();

                if (oldStatus == UserTaskStatus.InProgress && GetAggregateStatus() == UserTaskStatus.InReview)
                {
                    if (HasIterations())
                        throw new BadRequestException($"This {nameof(StageTask)} has {nameof(Iteration)}s. " +
                            $"You can only move to {UserTaskStatus.Done}.");

                    AddIteration();
                }
            }
        }

        public void DetachUser(Guid userId)
        {
            this.Included(e => e.UserTasks);

            if (UserAttached(userId, out Guid? _) == false)
                return;

            var userTask = GetExistingUserTaskOrThrowException(userId, withIsDetached: false);
            userTask.IsDetached = true;

            userTask.Delete();

            AddDomainEvent(new UserDetachedFromTaskEvent(
                markTaskId: Id,
                oldPerformerId: userTask.UserId,
                userTaskId: userTask.Id));
        }

        public void Update(string name, string description, Period period)
        {
            this.Included(e => e.UserTasks);

            this.Validate().HasAggregateStatus(UserTaskStatus.New, UserTaskStatus.Paused);

            SetName(name);
            SetDescription(description);
            SetPeriod(period);
        }

        private void SetName(string newName)
        {
            var oldName = Name;
            if (oldName != newName)
            {
                AddDomainEvent(new MarkTaskNameChangedEvent(
                    markTaskId: Id,
                    oldName: oldName,
                    newName: newName));

                Name = newName;
            }
        }

        private void SetDescription(string newDescription)
        {
            string oldDescription = Description;
            if (oldDescription != newDescription)
            {
                AddDomainEvent(new MarkTaskDescriptionChangedEvent(
                    markTaskId: Id,
                    oldDescription: oldDescription,
                    newDescription: newDescription));

                Description = newDescription;
            }
        }

        public void SetPlannedTime(Guid userId, DateTime date, int minutes)
        {
            this.Included(e => e.UserTasks);

            this.Validate().HasAggregateStatus(UserTaskStatus.New);

            var userTask = GetExistingUserTaskOrThrowException(userId, withIsDetached: false);

            userTask.SetPlannedTime(userId, Id, date, minutes);
        }

        public void SetActualTime(Guid userId, DateTime date, int minutes, Guid? userTaskId)
        {
            this.Included(e => e.UserTasks);

            this.Validate().CurrentDateLessThanOrEqual(date);

            var userTask = GetExistingUserTaskOrThrowExceptionByIdOrUserId(
                userId: userId,
                userTaskId: userTaskId);

            bool isServiceTask = IsServiceTask();

            if (isServiceTask == false)
            {
                if (userTask.Status == UserTaskStatus.New)
                    throw new BadRequestException("Cannot set actual time to UserTask with status 'New'");
            }

            userTask.SetActualTime(userId, Id, date, minutes, isServiceTask);
        }

        public void SetTimesheetStatus(Guid userId, DateTime date, TimesheetStatus status, Guid userTaskId)
        {
            this.Included(e => e.UserTasks);

            this.Validate().CurrentDateLessThanOrEqual(date);

            var userTask = GetExistingUserTaskOrThrowExceptionByIdOrUserId(
               userId: userId,
               userTaskId: userTaskId);

            userTask.SetDayStatus(userId, Id, date, status);
        }

        public bool IsMarkTask()
        {
            return StageMarkId != null;
        }

        public bool IsServiceTask()
        {
            return StageMarkId == null && StageId == null;
        }

        public void AttachUserToServiceTaskIfNotAttached(Guid userId)
        {
            this.Included(e => e.UserTasks);

            if (UserAttached(userId, out var _))
                return;

            var userTask = new UserTask(this, userId);
            UserTasks.Add(userTask);
        }

        public void SetServiceTaskTime(Guid userId, DateTime date, int minutes)
        {
            var userTask = GetExistingUserTaskOrThrowException(userId, withIsDetached: false);

            userTask.SetServiceTaskTime(date, minutes);
        }

        public void SetPeriod(Period newPeriod)
        {
            if (IsStageTask())
                this.Validate().NewPeriodInStagePeriod(newPeriod);

            if (IsMarkTask())
                this.Validate().NewPeriodInStageMarkPeriod(newPeriod);

            var oldPeriod = GetPeriod();
            if (oldPeriod.Equals(new Period()) == false && oldPeriod.Equals(newPeriod) == false)
                AddDomainEvent(new MarkTaskPeriodChangedEvent(
                    markTaskId: Id,
                    oldPeriod: oldPeriod,
                    newPeriod: newPeriod));

            StartDate = newPeriod.Start;
            EndDate = newPeriod.End;
        }

        private bool HasIterations()
        {
            return Iterations.Any();
        }

        private Guid UserAttachment(Guid userId, Guid currentUserId, Guid? teamId, bool publishEvents = true)
        {
            DomainAsserts.Included(UserTasks);

            var userTask = UserTasks //тут фильтр на IsDeleted НЕ нужен
                .FirstOrDefault(ut => ut.UserId == userId && !ut.IsDetached && ut.Status != UserTaskStatus.Done);

            if (userTask != null)
            {
                userTask.Recovery();

                return userTask.Id;
            }

            userTask = new UserTask(this, userId, teamId);
            UserTasks.Add(userTask);

            if (publishEvents)
            {
                //todo: убрать после мёржа Notifications использовать только UserAttachedToTaskEventHandler
                AddDomainEvent(new UserAssigendToTaskEvent(
                    whoAssignedUserId: currentUserId,
                    taskId: Id,
                    userId: userId,
                    date: DateTimeOffset.UtcNow));

                AddDomainEvent(domainEvent: new UserAttachedToTaskEvent(
                    markTaskId: Id,
                    newPerformerId: userTask.UserId,
                    userTaskId: userTask.Id));
            }

            return userTask.Id;
        }

        private void AddIteration()
        {
            this.Included(e => e.Iterations);
            this.Included(e => e.StageMark);
            this.Included(e => e.StageMark.Mark);

            var checkList = StageMark.Mark.GetCheckListOrDefault();

            Iteration iteration = new Iteration(this, checkList);

            Iterations.Add(iteration);
        }

        //todo: избавиться от этого когда с фронта будет всегда приходить userTaskId
        private UserTask GetExistingUserTaskOrThrowExceptionByIdOrUserId(Guid userId, Guid? userTaskId)
        {
            if (IsServiceTask() == false)
            {
                if (userTaskId == null)
                    throw new BadRequestException($"{nameof(userTaskId)} most be set for not ServiceTask");

                return GetExistingUserTaskOrThrowException(userTaskId.Value);
            }
            else
            {
                return GetExistingUserTaskOrThrowException(userId, withIsDetached: true);
            }
        }

        //todo: похожи
        private UserTask GetExistingUserTaskOrThrowException(Guid userId, bool withIsDetached)
        {
            var userTask = UserTasks
                .Where(ut => withIsDetached ? true : !ut.IsDetached)
                .Where(ut => !ut.IsDeleted)
                .FirstOrDefault(ut => ut.UserId == userId);

            if (userTask == null)
                throw new BadRequestException("User cannot assigned to a task!");

            return userTask;
        }

        private UserTask GetExistingUserTaskOrThrowException(Guid userTaskId)
        {
            var userTask = UserTasks
                .Where(ut => !ut.IsDeleted)
                .FirstOrDefault(ut => ut.Id == userTaskId);

            if (userTask == null)
                throw new BadRequestException("User cannot assigned to a task!");

            return userTask;
        }

        private bool UserAttached(Guid userId, out Guid? userTaskId)
        {
            var foundUserTask = UserTasks
                .Where(userTask =>
                    !userTask.IsDeleted && !userTask.IsDetached && userTask.Status != UserTaskStatus.Done)
                .FirstOrDefault(userTask => userTask.UserId == userId);

            userTaskId = foundUserTask?.Id;

            return foundUserTask != null;
        }

        private bool HasUserTasks(Func<UserTask, bool> func)
        {
            DomainAsserts.Included(UserTasks);

            return UserTasks.Any(func);
        }

        private void ValidateStatusChange(UserTaskStatus currentStatus, UserTaskStatus newStatus)
        {
            if (IsMarkTask())
            {
                if (markTaskValidStatusTransmissions.Contains((currentStatus, newStatus)) == false)
                    throw new BadRequestException("Invalid change status");

                return;
            }

            if (stageTaskValidStatusTransmissions.Contains((currentStatus, newStatus)) == false)
                throw new BadRequestException("Invalid change status");
        }

        private bool IsStatusTransmissionsNeededMessage(UserTaskStatus currentStatus, UserTaskStatus newStatus)
        {
            return currentStatus == UserTaskStatus.InProgress && newStatus == UserTaskStatus.Paused;
        }
    }
}
