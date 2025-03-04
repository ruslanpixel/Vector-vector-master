using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.UserSettings;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.UserSettings
{
    public sealed class GetAllUserSettingsQuery
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllUserSettingsQuery(
            ICurrentUserStorage currentUserStorage,
            IGetQueryableQuery getQueryableQuery)
        {
            _currentUserStorage = currentUserStorage;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<UserSettingModel[]> ExecuteAsync()
        {
            var currentUserId = (await _currentUserStorage.GetCurrentUserAsync()).Id;

            return await _getQueryableQuery.Execute<UserSetting>()
                .Where(userSetting => userSetting.UserId == currentUserId)
                .Select(userSetting => new UserSettingModel
                {
                    Key = userSetting.Key,
                    Data = userSetting.Data
                })
                .ToArrayAsync();
        }
    }
}
