using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Services
{
    public sealed class ServiceTasksService
    {
        internal IUserTasksRepository UserTasksRepository { get; }
        internal AvailableTimeService AvailableTimeService { get; }

        public ServiceTasksService(IUserTasksRepository userTasksRepository,
            AvailableTimeService availableTimeService)
        {
            UserTasksRepository = userTasksRepository;
            AvailableTimeService = availableTimeService;
        }

        public async Task SetTimeToServiceTask(StageTask serviceTask, Guid userId, DateTime date, int minutes)
        {
            await this.Validate().CanBeSetServiceTaskTime(userId, serviceTask.Id, date, minutes);

            serviceTask.AttachUserToServiceTaskIfNotAttached(userId);
            serviceTask.SetServiceTaskTime(userId, date, minutes);
        }
    }
}
