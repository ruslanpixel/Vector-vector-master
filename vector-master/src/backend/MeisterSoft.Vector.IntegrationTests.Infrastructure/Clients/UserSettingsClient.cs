using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.UserSettings;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class UserSettingsClient : BaseClient
    {
        public UserSettingsClient(HttpClientFacade client) : base(client, "userSettings")
        {

        }

        public async Task<Response> SetUserSettings(string userSettingKey, UserSettingModel userSettingModel)
        {
            return await Put($"{userSettingKey}", userSettingModel);
        }

        public async Task<Response<UserSettingModel>> GetUserSettings(string userSettingKey)
        {
            return await Get<UserSettingModel>($"{userSettingKey}");
        }
    }
}
