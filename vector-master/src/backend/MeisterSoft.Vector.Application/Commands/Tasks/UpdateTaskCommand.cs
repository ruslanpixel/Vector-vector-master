using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Services;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands
{
    public class UpdateTaskCommand
    {
        private readonly IStageMarksRepository _stageMarksRepository;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly UserTasksService _userTasksService;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public UpdateTaskCommand(
            IStageMarksRepository stageMarksRepository,
            ICurrentUserStorage currentUserStorage,
            UserTasksService userTasksService,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand,
            IDomainEventPublisher domainEventPublisher)
        {
            _stageMarksRepository = stageMarksRepository;
            _currentUserStorage = currentUserStorage;
            _userTasksService = userTasksService;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task ExecuteAsync(Guid taskId, UpdateTaskModel taskModel)
        {
            string name = taskModel.Name;
            string description = taskModel.Description;
            DateTime startDate = taskModel.StartDate.Value;
            DateTime endDate = taskModel.EndDate.Value;

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId,
                $"{nameof(StageTask.UserTasks)}.{nameof(UserTask.UserTaskRelations)}.{nameof(UserTaskRelation.Comments)}",
                $"{nameof(StageTask.StageMark)}.{nameof(StageMark.Stage)}",
                $"{nameof(StageTask.Stage)}");

            if (task == null || task.IsServiceTask())
                throw new EntityNotFoundException<StageTask>(taskId);

            var stageMarkId = task.StageMarkId.GetValueOrDefault();

            if (task.Name != name && await _stageMarksRepository.ContainsTaskWithName(stageMarkId, name))
                throw new BadRequestException("Task with same name already exists!");

            var period = new Period(startDate, endDate);
            task.Update(
                name: name,
                description: description,
                period: period);

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var newPerformer = taskModel.Performer;

            var activePerformer = task.GetActivePerformer();

            if (newPerformer != null && activePerformer == null)
            {
                await _userTasksService.AttachUser(task, newPerformer.UserId, currentUserId,
                    newPerformer.TeamId);
            }

            if (newPerformer == null && activePerformer != null)
            {
                task.DetachUser(activePerformer.UserId);
            }

            //todo: убрать эту логику и перенести в сервис
            if (newPerformer != null && activePerformer != null &&
                (newPerformer.UserId != activePerformer.UserId || newPerformer.TeamId != activePerformer.TeamId))
            {
                if (task.GetAggregateStatus() == Domain.Entities.Base.UserTaskStatus.New)
                {
                    task.DetachUser(activePerformer.UserId);
                    await _userTasksService.AttachUser(task, newPerformer.UserId, currentUserId,
                        newPerformer.TeamId);
                }
                else
                    await _userTasksService.ChangeAttachedUser(task, newPerformer.UserId, currentUserId,
                        newPerformer.TeamId);
            }

            await _updateCommand.ExecuteAsync(task);

            _domainEventPublisher.Publish(new TaskUpdatedEvent());
        }
    }
}
