using MeisterSoft.Vector.Application.Models.Emails;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Infrastructure.Storages
{
    public interface IEmailServerSettingsStorage
    {
        Task SetEmailServerSettings(EmailServerSettingsModel emailServerSettingsModel);
        Task<EmailServerSettingsModel> GetEmailServerSettings();
    }
}
