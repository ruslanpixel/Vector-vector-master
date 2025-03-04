using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Queries.UserTasks
{
    public sealed class GetAvailablePlannedTimeQuery
    {
        private readonly AvailableTimeService _availableTimeService;

        public GetAvailablePlannedTimeQuery(AvailableTimeService availableTimeService)
        {
            _availableTimeService = availableTimeService;
        }

        public async Task<KeyValuePair<DateTime, int>[]> ExecuteAsync(AvailableTimeRequestModel availableTimeRequestModel)
        {
            Guid userId = availableTimeRequestModel.UserId;
            DateTime[] dates = availableTimeRequestModel.Dates.Select(date => date.Date).ToArray();

            return (await _availableTimeService.GetAvailablePlannedMinutes(userId, dates)).ToArray();
        }
    }
}
