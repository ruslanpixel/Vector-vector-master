using MeisterSoft.Common;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;

namespace MeisterSoft.Vector.Domain.Services
{
    public sealed class AvailableTimeService
    {
        private readonly IDomainSchemeTimeService _domainSchemeTimeService;
        private readonly IUserTasksRepository _userTasksRepository;
        private readonly AvailableServiceTaskTimeService _availableServiceTaskTimeService;

        public AvailableTimeService(
            IDomainSchemeTimeService domainSchemeTimeService,
            IUserTasksRepository userTasksRepository,
            AvailableServiceTaskTimeService availableServiceTaskTimeService)
        {
            _domainSchemeTimeService = domainSchemeTimeService;
            _userTasksRepository = userTasksRepository;
            _availableServiceTaskTimeService = availableServiceTaskTimeService;
        }

        public async Task<int> GetAvailableServiceTaskTimes(Guid userId, DateTime date)
        {
            return (await GetAvailableServiceTaskTimes(userId, new[] { date })).First().Value;
        }

        public async Task<Dictionary<DateTime, int>> GetAvailableServiceTaskTimes(Guid userId, DateTime[] dates)
        {
            int schemeTimeInMinutes = await _domainSchemeTimeService.GetSchemeTime();

            var byAllTasksDictionary = await _userTasksRepository.GetTotalPlannedMinutesForAllTasks(userId, dates);
            var byOnlyServiceTasksDictionary = await _userTasksRepository.GetTotalServiceTaskTime(userId, dates);

            byAllTasksDictionary.FillMissingKeys(dates, 0);
            byOnlyServiceTasksDictionary.FillMissingKeys(dates, 0);

            return dates.Select(date =>
            {
                int totalTimeByMarkTasksInMinutes = byAllTasksDictionary[date] - byOnlyServiceTasksDictionary[date];
                if (totalTimeByMarkTasksInMinutes < 0)
                    totalTimeByMarkTasksInMinutes = 0;
                int totalTimeByServiceTasksInMinutes = byOnlyServiceTasksDictionary[date];

                var availableServiceTaskTime = _availableServiceTaskTimeService.GetAvailableServiceTaskTime(
                    schemeTimeInMinutes, totalTimeByMarkTasksInMinutes, totalTimeByServiceTasksInMinutes);

                return KeyValuePair.Create(date, availableServiceTaskTime);
            }).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        public async Task<int> GetAvailablePlannedMinutes(Guid userId, DateTime date)
        {
            return (await GetAvailablePlannedMinutes(userId, new[] { date })).First().Value;
        }

        public async Task<Dictionary<DateTime, int>> GetAvailablePlannedMinutes(Guid userId, DateTime[] dates)
        {
            var dictionary = await _userTasksRepository.GetTotalPlannedMinutesForAllTasks(userId, dates);

            dictionary.FillMissingKeys(dates, 0);
            dictionary.MutateValues(value => DomainConsts.MaxPlannedMinutesForAllTasksInDay - value);

            return dictionary;
        }

        public async Task<int> GetAvailableActualMinutes(Guid userId, DateTime date)
        {
            int totalActualMinutes = await _userTasksRepository.GetTotalActualMinutesForAllTasks(userId, date);

            return DomainConsts.MaxActualMinutesForAllTasksInDay - totalActualMinutes;
        }
    }
}
