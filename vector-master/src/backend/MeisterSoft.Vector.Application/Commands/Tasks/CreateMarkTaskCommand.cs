using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Tasks
{
    public class CreateMarkTaskCommand
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly UserTasksService _userTasksService;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public CreateMarkTaskCommand(
            ICurrentUserStorage currentUserStorage,
            UserTasksService userTasksService,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _currentUserStorage = currentUserStorage;
            _userTasksService = userTasksService;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task<TaskModel> ExecuteAsync(CreateMarkTaskModel createMarkTaskModel)
        {
            Guid stageMarkId = createMarkTaskModel.StageMarkId.GetValueOrDefault();
            DateTime startDate = createMarkTaskModel.StartDate.GetValueOrDefault();
            DateTime endDate = createMarkTaskModel.EndDate.GetValueOrDefault();

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId,
                nameof(StageMark.StageTasks),
                nameof(StageMark.Stage));

            if (stageMark == null)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            StageTask markTask = new StageTask
            {
                StageMarkId = stageMarkId,
                StageMark = stageMark,
                Name = createMarkTaskModel.Name,
                Description = createMarkTaskModel.Description
            };

            markTask.UserTasks = new List<UserTask>();

            var period = new Period(startDate, endDate);
            markTask.SetPeriod(period);

            stageMark.AddTask(markTask);

            Guid? userTaskId = null;
            if (createMarkTaskModel.Performer != null)
            {
                //todo: валидировать пользователя и команду
                Guid userId = createMarkTaskModel.Performer.UserId;
                Guid teamId = createMarkTaskModel.Performer.TeamId;

                userTaskId = await _userTasksService.AttachUser(markTask, userId, currentUserId, teamId);
            }

            await _updateCommand.ExecuteAsync(stageMark);

            return new TaskModel(markTask, userTaskId);
        }
    }
}
