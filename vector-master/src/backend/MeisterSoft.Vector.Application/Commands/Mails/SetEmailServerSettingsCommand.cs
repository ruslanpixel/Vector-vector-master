using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.Models.Emails;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Mails
{
    public sealed class SetEmailServerSettingsCommand
    {
        private readonly IEmailServerSettingsStorage _emailServerSettingsStorage;

        public SetEmailServerSettingsCommand(IEmailServerSettingsStorage emailServerSettingsStorage)
        {
            _emailServerSettingsStorage = emailServerSettingsStorage;
        }

        public async Task ExecuteAsync(EmailServerSettingsModel emailServerSettingsModel)
        {
            await _emailServerSettingsStorage.SetEmailServerSettings(emailServerSettingsModel);
        }
    }
}
