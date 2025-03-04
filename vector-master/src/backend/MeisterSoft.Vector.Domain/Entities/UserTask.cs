using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Events.UserTasks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class UserTask : Entity
    {
        public static readonly DateTime DefaultDateToSetPlannedHoursAfterAttachedUser = DateTime.MinValue;

        private readonly int defaultPlannedHoursToSetAfterAttachedUser = 0;

        public Guid UserId { get; private set; }

        public Guid TaskId { get; private set; }
        public StageTask Task { get; private set; }

        public Guid? TeamId { get; set; }
        public Team Team { get; set; }

        public ICollection<UserTaskRelation> UserTaskRelations { get; private set; }

        public UserTaskStatus Status { get; private set; }

        /// <summary>
        /// Юзер деатачится не удаляется, заменяется новым пользователем
        /// </summary>
        /// <returns></returns>
        public bool IsDetached { get; set; }

        /// <summary>
        /// For EF
        /// </summary>
        private UserTask()
        {

        }

        /// <summary>
        /// It is UserTask by ServiceTask
        /// </summary>
        public UserTask(StageTask serviceTask, Guid userId) : this(serviceTask, userId, null)
        {

        }

        /// <summary>
        ///  It is UserTask by MarkTask
        /// </summary>
        public UserTask(StageTask markTask, Guid userId, Guid? teamId)
        {
            UserId = userId;
            TaskId = markTask.Id;
            Task = markTask;
            TeamId = teamId;
            Status = UserTaskStatus.New;

            UserTaskRelations = new List<UserTaskRelation>();

            SetStartedPlannedHours(userId, Task.Id);
        }

        public void RemoveFuturePlannedTime()
        {
            this.Included(e => e.UserTaskRelations);

            var userTaskRelations = UserTaskRelations
                .Where(a => !a.IsDeleted)
                .Where(a => a.Date.Date > DateTime.Now.Date)
                .ToArray();

            foreach (var userTaskRelation in userTaskRelations)
                userTaskRelation.RemoveFuturePlannedTime();
        }

        public void Delete()
        {
            DomainAsserts.Included(UserTaskRelations);

            IsDeleted = true;

            var userTaskRelations = UserTaskRelations.Where(utr => !utr.IsDeleted);

            foreach (var userTaskRelation in userTaskRelations)
                userTaskRelation.Delete();
        }

        public void Recovery()
        {
            DomainAsserts.Included(UserTaskRelations);

            IsDeleted = false;

            var startedUserTaskRelation = GetOrCreateStartedUserTaskRelation();

            startedUserTaskRelation.Recovery();
        }

        public void SetServiceTaskTime(DateTime date, int minutes)
        {
            this.Included(e => e.UserTaskRelations);

            var userTaskRelation = GetOrCreateUserTaskRelation(date);

            userTaskRelation.SetServiceTaskTime(minutes);
        }

        public void SetPlannedTime(Guid userId, Guid taskId, DateTime date, int plannedMinutesToSet)
        {
            this.Included(e => e.UserTaskRelations);

            UserTaskRelation userTaskRelation = GetOrCreateUserTaskRelation(date);

            userTaskRelation.SetPlannedTime(plannedMinutesToSet);
        }

        public void SetActualTime(Guid userId, Guid taskId, DateTime date, int actualMinutesToSet, bool isServiceTask)
        {
            this.Included(e => e.UserTaskRelations);

            UserTaskRelation userTaskRelation = GetOrCreateUserTaskRelation(date);

            userTaskRelation.SetActualTime(actualMinutesToSet, isServiceTask);
        }

        public void ChangeStatus(UserTaskStatus newStatus, string message, bool isAutoChange)
        {
            DomainAsserts.EnumDefined(newStatus);

            var oldStatus = Status;

            Status = newStatus;

            AddDomainEvent(new UserTaskStatusChangedEvent(
                markTaskId: TaskId,
                userTaskId: Id,
                performerId: UserId,
                oldStatus: oldStatus,
                newStatus: newStatus,
                message: message,
                isAutoChange: isAutoChange));
        }

        /// <summary>
        /// Так как сейчас все отчёты выбирают пользователей, только с запланированным/списанным временем,
        /// то сейчас надо при добавлении пользователя на задачу списывать время для корректного отображения в них.
        /// </summary>
        private void SetStartedPlannedHours(Guid userId, Guid taskId)
        {
            SetPlannedTime(
                userId: userId,
                taskId: taskId,
                date: DefaultDateToSetPlannedHoursAfterAttachedUser,
                plannedMinutesToSet: defaultPlannedHoursToSetAfterAttachedUser);
        }

        public void SetDayStatus(Guid userId, Guid taskId, DateTime date, TimesheetStatus status)
        {
            this.Included(e => e.UserTaskRelations);

            UserTaskRelation userTaskRelation = GetOrCreateUserTaskRelation(date);

            userTaskRelation.SetStatus(status);
        }

        public Comment AddComment(DateTime date, Guid createdForId, string text, Guid taskId)
        {
            DomainAsserts.Included(UserTaskRelations);
            DomainAsserts.NotNull(text);

            UserTaskRelation userTaskRelation = GetOrCreateUserTaskRelation(date);

            return userTaskRelation.AddComment(date, createdForId, text, taskId);
        }

        private UserTaskRelation GetOrCreateStartedUserTaskRelation()
        {
            return GetOrCreateUserTaskRelation(DefaultDateToSetPlannedHoursAfterAttachedUser);
        }

        private UserTaskRelation GetOrCreateUserTaskRelation(DateTime date)
        {
            var userId = UserId;
            var taskId = TaskId;

            var userTaskRelation = UserTaskRelations
                .FirstOrDefault(utr => utr.Date.Date == date.Date);

            if (userTaskRelation != null && userTaskRelation.IsDeleted)
                userTaskRelation.Recovery();

            if (userTaskRelation == null)
            {
                userTaskRelation = new UserTaskRelation(
                    date: date,
                    userId: userId,
                    taskId: taskId);

                UserTaskRelations.Add(userTaskRelation);
            }

            return userTaskRelation;
        }
    }
}
