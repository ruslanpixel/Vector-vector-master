using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.ServiceTasks
{
    public sealed class GetAvailableServiceTaskTimeQuery
    {
        private readonly AvailableTimeService _availableTimeService;

        public GetAvailableServiceTaskTimeQuery(AvailableTimeService availableTimeService)
        {
            _availableTimeService = availableTimeService;
        }

        public async Task<KeyValuePair<DateTime, int>[]> ExecuteAsync(
            AvailableTimeRequestModel availableTimeRequestModel)
        {
            Guid userId = availableTimeRequestModel.UserId;
            DateTime[] dates = availableTimeRequestModel.Dates.Select(date => date.Date).ToArray();

            return (await _availableTimeService.GetAvailableServiceTaskTimes(userId, dates)).ToArray();
        }
    }
}
