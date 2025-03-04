using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Mails
{
    public interface IEmailSender
    {
        Task SendEmail(EmailContent emailContent);
    }
}