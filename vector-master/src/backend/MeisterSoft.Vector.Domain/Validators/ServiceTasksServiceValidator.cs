using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Services;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Domain.Validators
{
    public sealed class ServiceTasksServiceValidator
    {
        private readonly ServiceTasksService _serviceTasksService;

        public ServiceTasksServiceValidator(ServiceTasksService serviceTasksService)
        {
            _serviceTasksService = serviceTasksService;
        }

        public async Task CanBeSetServiceTaskTime(Guid userId, Guid serviceTaskId, DateTime date,
            int newServiceTaskTimeInMinutes)
        {
            await TotalSumOfServiceTaskTimeLessThenOrEqualToSchemeTime(userId, serviceTaskId, date,
                newServiceTaskTimeInMinutes);
            await TotalSumOfServiceTaskTimeAndPlannedTimeThenOrEqualToMaxPlannedTime(userId, serviceTaskId,
                date, newServiceTaskTimeInMinutes);
        }

        private async Task TotalSumOfServiceTaskTimeAndPlannedTimeThenOrEqualToMaxPlannedTime(Guid userId,
            Guid serviceTaskId, DateTime date, int newServiceTaskTimeInMinutes)
        {
            int currentServiceTaskTimeInMinutes =
                await _serviceTasksService.UserTasksRepository.GetCurrentServiceTaskTime(userId, serviceTaskId, date);
            int availablePlannedTimeInMinutes = await _serviceTasksService.AvailableTimeService.GetAvailablePlannedMinutes(userId, date);
            int increasedServiceTaskInMinutes = newServiceTaskTimeInMinutes - currentServiceTaskTimeInMinutes;

            var totalTimeMoreThenAvaliable = increasedServiceTaskInMinutes > availablePlannedTimeInMinutes;

            if (totalTimeMoreThenAvaliable)
                throw new BadRequestException("Cannot set service task time more than avaliable (for all tasks).");
        }

        private async Task TotalSumOfServiceTaskTimeLessThenOrEqualToSchemeTime(Guid userId, Guid serviceTaskId,
            DateTime date, int newServiceTaskTimeInMinutes)
        {
            int currentServiceTaskTimeInMinutes =
                await _serviceTasksService.UserTasksRepository.GetCurrentServiceTaskTime(userId, serviceTaskId, date);
            int increasedServiceTaskTimeInMinutes = newServiceTaskTimeInMinutes - currentServiceTaskTimeInMinutes;
            int availableServiceTaskTimeInMinutes =
                await _serviceTasksService.AvailableTimeService.GetAvailableServiceTaskTimes(userId, date);
            var totalTimeMoreThenAvaliable
                = increasedServiceTaskTimeInMinutes > availableServiceTaskTimeInMinutes;

            if (totalTimeMoreThenAvaliable)
                throw new BadRequestException("Cannot set service task time more than scheme (for all service tasks).");
        }
    }
}
