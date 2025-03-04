using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events.UserTasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Services
{
    public sealed class UserTasksService
    {
        private readonly IDomainEventPublisher _domainEventPublisher;

        internal AvailableTimeService AvailableTimeService { get; }
        internal IUserTasksRepository UserTasksRepository { get; }
        internal ITeamsRepository TeamsRepository { get; }
        internal IStageMarksRepository StageMarksRepository { get; }

        public UserTasksService(
            ITeamsRepository teamsRepository,
            IStageMarksRepository stageMarksRepository,
            AvailableTimeService availableTimeService,
            IDomainEventPublisher domainEventPublisher,
            IUserTasksRepository userTasksRepository)
        {
            TeamsRepository = teamsRepository;
            StageMarksRepository = stageMarksRepository;
            AvailableTimeService = availableTimeService;
            _domainEventPublisher = domainEventPublisher;
            UserTasksRepository = userTasksRepository;
        }

        public async Task<Guid> AttachUser(StageTask task, Guid userId, Guid currentUserId, Guid? teamId)
        {
            if (task.IsServiceTask() == false)
            {
                if (teamId == null)
                    throw new BadRequestException("TeamId must be set to MarkTask");

                await this.Validate().ContainsTeamOnStageMark(teamId.Value, task.StageMarkId.Value);
                await this.Validate().ContainsUserInTeam(userId, teamId.Value);
            }

            return task.AttachUser(userId, currentUserId, teamId);
        }

        public async Task ChangeAttachedUser(StageTask task, Guid userId, Guid currentUserId, Guid? teamId)
        {
            if (task.IsServiceTask() == false)
            {
                if (teamId == null)
                    throw new BadRequestException("TeamId must be set to MarkTask");

                await this.Validate().ContainsTeamOnStageMark(teamId.Value, task.StageMarkId.Value);
                await this.Validate().ContainsUserInTeam(userId, teamId.Value);
            }

            task.ChangeAttachedUser(userId, currentUserId, teamId);
        }

        //---PlannedTime-----------------------------------------------------------------------------------------------

        public async Task SetPlannedTimeToTask(StageTask task, Guid userId, DateTime date, int minutes)
        {
            DomainAsserts.NotNull(task);

            await SetPlannedTimeToTaskPrivate(task, userId, date, minutes);
        }

        public async Task MultipleSetPlannedTimeToTask(StageTask task, Guid userId, DateTime[] days, int minutes)
        {
            DomainAsserts.NotNull(task);
            DomainAsserts.NotNull(days);

            foreach (var date in days)
                await SetPlannedTimeToTaskPrivate(task, userId, date, minutes);
        }

        private async Task SetPlannedTimeToTaskPrivate(StageTask task, Guid userId, DateTime date, int minutes)
        {
            await this.Validate().CanBeSetPlannedTime(userId, task.Id, date, minutes);

            task.SetPlannedTime(userId, date, minutes);
        }

        //---ActualTime------------------------------------------------------------------------------------------------

        public async Task SetActualTimeToTask(StageTask task, Guid userId, DateTime date, int minutes, Guid? userTaskId)
        {
            DomainAsserts.NotNull(task);

            await SetActualTimeToTaskPrivate(task, userId, date, minutes, userTaskId);
        }

        public async Task MultipleSetActualTimeToTask(StageTask task, Guid userId, DateTime[] days, int minutes,
            Guid userTaskId)
        {
            DomainAsserts.NotNull(task);
            DomainAsserts.NotNull(days);

            foreach (var date in days)
                await SetActualTimeToTaskPrivate(task, userId, date, minutes, userTaskId);
        }

        private async Task SetActualTimeToTaskPrivate(StageTask task, Guid userId, DateTime date, int minutes,
            Guid? userTaskId)
        {
            await this.Validate().CanBeSetActualTime(userId, task.Id, date, minutes);

            task.SetActualTime(userId, date, minutes, userTaskId);
        }

        //---TimesheetStatus-------------------------------------------------------------------------------------------

        public void MultipleSetTimesheetStatus(StageTask task, Guid userId, DateTime[] days, TimesheetStatus status,
            Guid userTaskId)
        {
            DomainAsserts.NotNull(task);
            DomainAsserts.NotNull(days);
            DomainAsserts.EnumDefined(status);

            foreach (DateTime date in days)
                task.SetTimesheetStatus(userId, date, status, userTaskId);

            _domainEventPublisher.Publish(new MultipleTimesheetStatusChangedEvent());
        }
    }
}
