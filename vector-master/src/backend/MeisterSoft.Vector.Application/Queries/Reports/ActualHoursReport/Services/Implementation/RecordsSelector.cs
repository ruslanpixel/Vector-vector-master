using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport.Services.Implementation
{
    public class RecordsSelector : IRecordsSelector
    {
        private readonly IUsersWithProviderNameSelector _usersWithProviderNameSelector;
        private readonly IUserDateActualTimeSelector _userDateActualTimeSelector;

        public RecordsSelector(
            IUsersWithProviderNameSelector usersWithProviderNameSelector,
            IUserDateActualTimeSelector userDateActualTimeSelector)
        {
            _usersWithProviderNameSelector = usersWithProviderNameSelector;
            _userDateActualTimeSelector = userDateActualTimeSelector;
        }

        public async Task<IEnumerable<UserAcualHoursRecord>> GetUserRecords(DateTime from, DateTime to)
        {
            var userDatesWithActualMinutes = await _userDateActualTimeSelector.GetUserDateActualTimes(from, to);

            var usersWithProviderNames = await _usersWithProviderNameSelector.GetUsersWithProviderName();

            var allDatesWithEmptyActualMinutes = (from, to).ToRange().Select(date => new UserDateWithActualMinutes
            {
                Date = date,
                ActualMinutes = 0
            }).ToArray();

            var allUserDatesWithActualMinutes = userDatesWithActualMinutes
                .GroupBy(userDateWithActualMinutes => userDateWithActualMinutes.UserId)
                .Select(groupByUser => new
                {
                    UserId = groupByUser.Key,
                    Dates = groupByUser
                        .Select(dateWithActualMinutes => new UserDateWithActualMinutes
                        {
                            Date = dateWithActualMinutes.Date,
                            ActualMinutes = dateWithActualMinutes.ActualMinutes
                        })
                        .Union(allDatesWithEmptyActualMinutes, new UserDateWithActualMinutesEqualityComparer())
                        .ToArray()
                })
                .SelectMany(a => a.Dates, (source, element) => new
                {
                    source.UserId,
                    element.Date,
                    element.ActualMinutes
                }).ToArray();

            var userWithActualMinutesRecords = usersWithProviderNames.Join(allUserDatesWithActualMinutes,
                outerKeySelector: userWithProviderName => userWithProviderName.UserId,
                innerKeySelector: userDateWithActualMinutes => userDateWithActualMinutes.UserId,
                resultSelector: (userWithProviderName, userDateWithActualMinutes) => new UserAcualHoursRecord
                {
                    UserId = userWithProviderName.UserId,
                    ProviderName = userWithProviderName.ProviderName,
                    UserName = userWithProviderName.UserName,
                    DisplayName = userWithProviderName.DisplayName,
                    Date = userDateWithActualMinutes.Date,
                    ActualMinutes = userDateWithActualMinutes.ActualMinutes
                }).ToArray();

            var userIdsWithRoles = usersWithProviderNames
                .Where(usersWithProviderName => usersWithProviderName.HasRoles)
                .Select(usersWithProviderName => usersWithProviderName.UserId)
                .ToArray();

            var userIdsWithActualMinutes = userDatesWithActualMinutes
                .Select(userDateWithActualMinutes => userDateWithActualMinutes.UserId)
                .Distinct()
                .ToArray();

            var userIdsWithRolesAndWithoutActualMinutes = userIdsWithRoles
                .Except(userIdsWithActualMinutes)
                .ToArray();

            var userWithoutActualMinutesRecords = userIdsWithRolesAndWithoutActualMinutes.Join(usersWithProviderNames,
                    outerKeySelector: userIdWithRolesAndWithoutActualMinutes => userIdWithRolesAndWithoutActualMinutes,
                    innerKeySelector: userWithProviderNames => userWithProviderNames.UserId,
                    resultSelector: (userIdWithRolesAndWithoutActualMinutes, userWithProviderNames)
                        => userWithProviderNames)
                .Select(userWithProviderName => new
                {
                    User = userWithProviderName,
                    Dates = allDatesWithEmptyActualMinutes // by ref
                })
                .SelectMany(a => a.Dates, (a, b) => new UserAcualHoursRecord
                {
                    UserId = a.User.UserId,
                    ProviderName = a.User.ProviderName,
                    UserName = a.User.UserName,
                    DisplayName = a.User.DisplayName,
                    Date = b.Date,
                    ActualMinutes = b.ActualMinutes
                })
                .ToArray();

            return userWithActualMinutesRecords
                .Union(userWithoutActualMinutesRecords)
                .OrderBy(record => record.DisplayName)
                .ThenBy(record => record.Date)
                .ToArray();
        }

        private class UserDateWithActualMinutesEqualityComparer : IEqualityComparer<UserDateWithActualMinutes>
        {
            public bool Equals(UserDateWithActualMinutes x, UserDateWithActualMinutes y)
            {
                return x.Date == y.Date;
            }

            public int GetHashCode(UserDateWithActualMinutes obj)
            {
                return obj.Date.GetHashCode();
            }
        }
    }
}
