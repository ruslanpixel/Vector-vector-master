using System;
using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Common;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Domain.Entities
{
    //todo: rename to UserTaskDay
    public sealed class UserTaskRelation : Entity
    {
        public DateTime Date { get; private set; }

        [Obsolete]
        public Guid TaskId { get; private set; }

        [Obsolete]
        public StageTask Task { get; private set; }

        [Obsolete]
        public Guid UserId { get; private set; }

        public Guid TimesheetId { get; private set; }
        public Timesheet Timesheet { get; private set; }

        public Guid? UserTaskId { get; private set; }
        public UserTask UserTask { get; private set; }

        public int PlannedMinutes { get; private set; }

        public int ActualMinutes { get; private set; }

        public TimesheetStatus Status { get; set; }

        public ICollection<Comment> Comments { get; private set; }

        private UserTaskRelation()
        {

        }

        public UserTaskRelation(DateTime date, Guid userId, Guid taskId)
        {
            Date = date;
            UserId = userId;
            TaskId = taskId;
            Timesheet = new Timesheet();
            Comments = new List<Comment>();
        }

        public void RemoveFuturePlannedTime()
        {
            PlannedMinutes = 0;
        }

        public Comment AddComment(DateTime date, Guid createdForId, string text, Guid taskId)
        {
            DomainAsserts.Included(Comments);

            var comment = new Comment(
                date: date,
                createdForId: createdForId,
                taskId: taskId,
                text: text);

            Comments.Add(comment);

            return comment;
        }

        public void Delete()
        {
            DomainAsserts.Included(Comments);

            IsDeleted = true;

            PlannedMinutes = 0;
            ActualMinutes = 0;
            Status = TimesheetStatus.New;

            var noDeletedComments = Comments.Where(c => !c.IsDeleted);
            foreach (var comment in noDeletedComments)
                comment.Delete();
        }

        public void Recovery()
        {
            IsDeleted = false;
        }

        public void SetPlannedTime(int plannedMinutesToSet)
        {
            if (plannedMinutesToSet / 60 > DateTimeConsts.HoursInDay)
                throw new BadRequestException("Сannot set planned hours more than days!");

            PlannedMinutes = plannedMinutesToSet;
        }

        public void SetActualTime(int actualMinutesToSet, bool isServiceTask)
        {
            if (actualMinutesToSet / 60 > DateTimeConsts.HoursInDay)
                throw new BadRequestException("Сannot set actual hours more than days!");

            if (Status == TimesheetStatus.Accepted)
                throw new BadRequestException("Cannot set actual hours to accepted task");

            if (isServiceTask == false)
            {
                //todo: uncomment at the end december of 2019
                //if (Timesheet.PlannedHours == 0)
                //    throw new BadRequestException("Cannot set actual hours to day has planned hours equal to 0.");

                //todo: uncomment at the end december of 2019
                //if (actualHoursToSet > Timesheet.PlannedHours)
                //    throw new BadRequestException("Cannot set actual hours more then planned hours");
            }

            ActualMinutes = actualMinutesToSet;

            if (Status == TimesheetStatus.Declined)
                Status = TimesheetStatus.Fixed;
        }

        public void SetServiceTaskTime(int minutes)
        {
            PlannedMinutes = minutes;
            ActualMinutes = minutes;
        }

        public void SetStatus(TimesheetStatus status)
        {
            DomainAsserts.EnumDefined(status);

            Status = status;
        }
    }
}
