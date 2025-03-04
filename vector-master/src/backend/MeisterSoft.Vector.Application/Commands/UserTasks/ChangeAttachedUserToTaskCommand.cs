using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Application.Validators;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class ChangeAttachedUserToTaskCommand
    {
        private readonly UserTasksService _userTasksService;
        private readonly UsersValidator _usersValidator;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly UserTaskTeamResolver _userTaskTeamResolver;
        private readonly IUpdateCommand _updateCommand;

        public ChangeAttachedUserToTaskCommand(
            UserTasksService userTasksService,
            UsersValidator usersValidator,
            ICurrentUserStorage currentUserStorage,
            IGetByIdQuery getByIdQuery,
            UserTaskTeamResolver userTaskTeamResolver,
            IUpdateCommand updateCommand)
        {
            _userTasksService = userTasksService;
            _usersValidator = usersValidator;
            _currentUserStorage = currentUserStorage;
            _getByIdQuery = getByIdQuery;
            _userTaskTeamResolver = userTaskTeamResolver;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(UserTaskTeamModel userTaskTeamModel)
        {
            Guid userId = userTaskTeamModel.UserId.Value;
            Guid taskId = userTaskTeamModel.TaskId.Value;
            Guid? teamId = userTaskTeamModel.TeamId;

            await _usersValidator.ValidateUserExistsAndHasAnyRoles(userId);

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId,
                $"{nameof(StageTask.UserTasks)}.{nameof(UserTask.UserTaskRelations)}",
                $"{nameof(StageMark)}.{nameof(StageMark.Mark)}",
                $"{nameof(StageTask.Iterations)}.{nameof(Iteration.Comments)}");

            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            //todo: Убрать этот resolve когда фронт будет посылать
            if (task.IsServiceTask() == false)
                teamId = await _userTaskTeamResolver.ResolveTeamIdOrThrownException(taskId, userId);

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            await _userTasksService.ChangeAttachedUser(task, userId, currentUserId, teamId);

            await _updateCommand.ExecuteAsync(task);
        }
    }
}
