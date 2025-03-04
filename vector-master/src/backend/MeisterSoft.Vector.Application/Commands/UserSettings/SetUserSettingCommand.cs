using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.UserSettings;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.UserSettings
{
    public sealed class SetUserSettingCommand
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ICreateCommand _createCommand;
        private readonly IUpdateCommand _updateCommand;

        public SetUserSettingCommand(
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery,
            ICreateCommand createCommand,
            IUpdateCommand updateCommand)
        {
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
            _createCommand = createCommand;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(string userSettingKey, UserSettingModel userSettingModel)
        {
            var data = userSettingModel.Data;

            var currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            var existentUserSetting = await _getQueryableQuery.Execute<UserSetting>()
                .Where(userSetting => userSetting.UserId == currentUserId)
                .Where(userSetting => userSetting.Key == userSettingKey)
                .FirstOrDefaultAsync();

            if (existentUserSetting == null)
            {
                existentUserSetting = new UserSetting
                {
                    UserId = currentUserId,
                    Key = userSettingKey,
                    Data = data
                };

                await _createCommand.ExecuteAsync(existentUserSetting);

                return;
            }

            existentUserSetting.Data = data;

            await _updateCommand.ExecuteAsync(existentUserSetting);
        }
    }
}
