using System;
using System.Linq;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Domain.Validators
{
    public class StageTaskValidator
    {
        private readonly StageTask _stageTask;

        public StageTaskValidator(StageTask stageTask)
        {
            _stageTask = stageTask;
        }

        public void CurrentDateLessThanOrEqual(DateTime date)
        {
            DateTime currentDate = DateTime.UtcNow.Date;

            if (date.Date > currentDate)
                throw new BadRequestException("Current date more then date");
        }

        /// <summary>
        /// As StageTask
        /// </summary>
        public void NewPeriodInStagePeriod(Period newPeriod)
        {
            _stageTask.Included(e => e.Stage);

            _stageTask.InParentPeriod(period: newPeriod, parentSelector: e => e.Stage);
        }

        // As MarkTask
        public void NewPeriodInStageMarkPeriod(Period newPeriod)
        {
            _stageTask.Included(e => e.StageMark);

            _stageTask.InParentPeriod(period: newPeriod, parentSelector: e => e.StageMark);
        }

        public void UserTaskHasPausedStatus()
        {
            if (_stageTask.GetAggregateStatus() != UserTaskStatus.Paused)
                throw new BadRequestException("User task does not have paused status!");
        }

        public void IsNotServiceTask()
        {
            if (_stageTask.IsServiceTask())
                throw new BadRequestException("Task is a service task!");
        }

        public void HasAggregateStatus(params UserTaskStatus[] userTaskStatuses)
        {
            bool hasAggregateStatus = userTaskStatuses.Contains(_stageTask.GetAggregateStatus());
            if (!hasAggregateStatus)
                throw new BadRequestException($"Task does not have aggregateStatus '" +
                                              $"{string.Join(", ", userTaskStatuses)}'");
        }

        public void IsNotOldUser(Guid newUserId)
        {
            Guid oldUser = _stageTask.UserTasks.First(a => a.Status == UserTaskStatus.Paused).UserId;
            if (newUserId == oldUser)
                throw new BadRequestException("This user is already set!");
        }
    }
}