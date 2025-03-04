using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Planning.TimeFund;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Planning
{
    public class GetTimeFundQuery
    {
        private readonly ITeamsRepository _teamsRepository;
        private readonly IUserTasksRepository _userTasksRepository;
        private readonly WorkingTimeService _workingTimeService;
        private readonly ICurrentUserStorage _currentUserStorage;

        public GetTimeFundQuery(
            ITeamsRepository teamsRepository,
            IUserTasksRepository userTasksRepository,
            WorkingTimeService workingTimeService,
            ICurrentUserStorage currentUserStorage)
        {
            _teamsRepository = teamsRepository;
            _userTasksRepository = userTasksRepository;
            _workingTimeService = workingTimeService;
            _currentUserStorage = currentUserStorage;
        }

        public async Task<TimeFundModel> ExecuteAsync(DatePeriodQueryModel datePeriodQueryModel)
        {
            var from = datePeriodQueryModel.From.GetValueOrDefault().Date;
            var to = datePeriodQueryModel.To.GetValueOrDefault().Date;

            if (from > to)
                throw new BadRequestException($"{nameof(DatePeriodQueryModel.From)} " +
                    $"is greater than {nameof(DatePeriodQueryModel.To)}");

            var currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var usersByTeams = await _teamsRepository.GetUsersByTeamsContainsUser(currentUserId);

            var userIds = usersByTeams
                .SelectMany(usersByTeam => usersByTeam.Value)
                .ToArray();

            var totalPlannedTimeDictionary =
                await _userTasksRepository.GetTotalPlannedMinutesForAllTasks(userIds, from, to);

            var workingTimeDictionary = await _workingTimeService.GetWorkingMinutes(from, to);

            return new TimeFundModel
            {
                Teams = usersByTeams
                    .Select(usersByTeam => new TimeFundTeamModel
                    {
                        TeamId = usersByTeam.Key,
                        Users = usersByTeam.Value.Select(userId => new TimeFundUserModel
                        {
                            UserId = userId,
                            Dates = (from, to).ToRange()
                                .Select(date =>
                                {
                                    var totalPlannedMinutes = 0;
                                    if (totalPlannedTimeDictionary.TryGetValue(userId, out var value))
                                        totalPlannedMinutes =
                                            value.FirstOrDefault(a => a.date.Date == date.Date).totalPlannedMinutes;

                                    return new TimeFundDateModel
                                    {
                                        Date = date,
                                        AvailableWorkingMinutes = workingTimeDictionary[date.Date] - totalPlannedMinutes
                                    };
                                })
                                .ToArray()
                        }).ToArray()
                    }).ToArray()
            };
        }
    }
}
