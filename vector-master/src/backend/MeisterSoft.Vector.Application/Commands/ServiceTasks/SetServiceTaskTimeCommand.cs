using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.ServiceTasks;
using MeisterSoft.Vector.Application.Validators;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.ServiceTasks
{
    public sealed class SetServiceTaskTimeCommand
    {
        private readonly ServiceTasksService _serviceTasksService;
        private readonly UsersValidator _usersValidator;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public SetServiceTaskTimeCommand(
            ServiceTasksService serviceTasksService,
            UsersValidator usersValidator,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _serviceTasksService = serviceTasksService;
            _usersValidator = usersValidator;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(SetServiceTaskTimeModel setServiceTaskTimeModel)
        {
            var serviceTaskId = setServiceTaskTimeModel.ServiceTaskId.GetValueOrDefault();
            var userId = setServiceTaskTimeModel.UserId.GetValueOrDefault();
            var minutes = setServiceTaskTimeModel.Minutes.GetValueOrDefault();
            var dates = setServiceTaskTimeModel.Dates.ToArray();

            await _usersValidator.ValidateUserExistsAndHasAnyRoles(userId);

            var serviceTask = await _getByIdQuery.ExecuteAsync<StageTask>(serviceTaskId,
                $"{nameof(StageTask.UserTasks)}.{nameof(UserTask.UserTaskRelations)}");

            if (serviceTask == null || serviceTask.IsServiceTask() == false)
                throw new EntityNotFoundException<StageTask>(serviceTaskId);

            foreach (var date in dates)
                await _serviceTasksService.SetTimeToServiceTask(serviceTask, userId, date, minutes);

            await _updateCommand.ExecuteAsync(serviceTask);
        }
    }
}
