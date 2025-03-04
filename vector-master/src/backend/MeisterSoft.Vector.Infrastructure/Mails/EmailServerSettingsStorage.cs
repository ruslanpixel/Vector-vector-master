using LicenseClient;
using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Models.Emails;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Storages.Mails
{
    public sealed class EmailServerSettingsStorage : IEmailServerSettingsStorage
    {
        private readonly ISettingsService _settingsService;
        private readonly ICryptoManager _cryptoManager;

        public EmailServerSettingsStorage(ISettingsService settingsService, ICryptoManager cryptoManager)
        {
            _settingsService = settingsService;
            _cryptoManager = cryptoManager;
        }

        public async Task SetEmailServerSettings(EmailServerSettingsModel emailServerSettingsModel)
        {
            var clonnedSettings = emailServerSettingsModel.Clone();
            clonnedSettings.Password = _cryptoManager.EncryptToString(clonnedSettings.Password);
            var settings = JsonConvert.SerializeObject(clonnedSettings);
            await _settingsService.SetSetting(EnvironmentParameterName.EmailServerSettings, settings);
        }

        public async Task<EmailServerSettingsModel> GetEmailServerSettings()
        {
            var settings = await _settingsService.GetSetting(EnvironmentParameterName.EmailServerSettings);

            if (settings == null)
                return null;

            var deserializeSettings = JsonConvert.DeserializeObject<EmailServerSettingsModel>(settings);
            deserializeSettings.Password = _cryptoManager.DecryptAsString(deserializeSettings.Password);

            return deserializeSettings;
        }
    }
}
