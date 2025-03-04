using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Application.Validators;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public sealed class AttachUserToTaskCommand
    {
        private readonly UserTasksService _userTasksService;
        private readonly UsersValidator _usersValidator;
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly UserTaskTeamResolver _userTaskTeamResolver;
        private readonly IUpdateCommand _updateCommand;

        public AttachUserToTaskCommand(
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

        public async Task<Guid> ExecuteAsync(UserTaskTeamModel userTaskTeamModel)
        {
            Guid userId = userTaskTeamModel.UserId.Value;
            Guid taskId = userTaskTeamModel.TaskId.Value;
            Guid? teamId = userTaskTeamModel.TeamId;

            await _usersValidator.ValidateUserExistsAndHasAnyRoles(userId);

            var task = await _getByIdQuery.ExecuteAsync<StageTask>(taskId,
                $"{nameof(StageTask.UserTasks)}.{nameof(UserTask.UserTaskRelations)}");

            if (task == null)
                throw new EntityNotFoundException<StageTask>(taskId);

            Guid currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            //todo: Убрать этот resolve когда фронт будет посылать
            if (task.IsServiceTask() == false)
                teamId = await _userTaskTeamResolver.ResolveTeamIdOrThrownException(taskId, userId);

            Guid userTaskId = await _userTasksService.AttachUser(task, userId, currentUserId, teamId);

            await _updateCommand.ExecuteAsync(task);

            return userTaskId;
        }
    }
}
