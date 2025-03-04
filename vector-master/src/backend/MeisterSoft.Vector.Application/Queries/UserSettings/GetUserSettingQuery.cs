using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.UserSettings;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.UserSettings
{
    public sealed class GetUserSettingQuery
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetUserSettingQuery(
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery)
        {
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<UserSettingModel> ExecuteAsync(string userSettingKey)
        {
            var currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var data = await _getQueryableQuery.Execute<UserSetting>()
                .Where(userSetting => userSetting.UserId == currentUserId)
                .Where(userSetting => userSetting.Key == userSettingKey)
                .Select(userSetting => userSetting.Data)
                .FirstOrDefaultAsync();

            return new UserSettingModel
            {
                Key = userSettingKey,
                Data = data
            };
        }
    }
}
