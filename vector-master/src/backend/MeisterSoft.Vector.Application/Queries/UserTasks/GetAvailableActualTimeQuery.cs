using MeisterSoft.Vector.Domain.Services;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.UserTasks
{
    public sealed class GetAvailableActualTimeQuery
    {
        private readonly AvailableTimeService _availableTimeService;

        public GetAvailableActualTimeQuery(AvailableTimeService availableTimeService)
        {
            _availableTimeService = availableTimeService;
        }

        public async Task<int> ExecuteAsync(Guid userId, DateTime date)
        {
            return await _availableTimeService.GetAvailableActualMinutes(userId, date);
        }
    }
}
