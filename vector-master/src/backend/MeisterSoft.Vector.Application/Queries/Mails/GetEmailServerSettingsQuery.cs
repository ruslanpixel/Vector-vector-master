using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Models.Emails;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Mails
{
    public sealed class GetEmailServerSettingsQuery
    {
        private readonly IEmailServerSettingsStorage _emailServerSettingsStorage;

        public GetEmailServerSettingsQuery(IEmailServerSettingsStorage emailServerSettingsStorage)
        {
            _emailServerSettingsStorage = emailServerSettingsStorage;
        }

        public async Task<EmailServerSettingsModel> ExecuteAsync()
        {
            var settings = await _emailServerSettingsStorage.GetEmailServerSettings();

            if (settings != null)
                settings.Password = null;

            return settings;
        }
    }
}
