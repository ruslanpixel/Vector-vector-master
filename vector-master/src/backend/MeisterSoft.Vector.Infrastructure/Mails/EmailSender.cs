using MeisterSoft.Vector.Application.Infrastructure.Storages;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Mails
{
    public sealed class EmailSender : IEmailSender
    {
        private readonly IEmailServerSettingsStorage _emailServerSettingsStorage;

        public EmailSender(IEmailServerSettingsStorage emailServerSettingsStorage)
        {
            _emailServerSettingsStorage = emailServerSettingsStorage;
        }

        public async Task SendEmail(EmailContent emailContent)
        {
            var settings = await _emailServerSettingsStorage.GetEmailServerSettings();
            if (settings == null)
                throw new Exception("Mail configuration is not set");

            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress(settings.SenderEmail, string.Empty, System.Text.Encoding.UTF8);
                foreach (var receiver in emailContent.Receivers)
                    message.To.Add(receiver);
                message.Subject = (string.IsNullOrWhiteSpace(settings.TopicPrefix) ? string.Empty : "[" + settings.TopicPrefix + "] ")
                    + emailContent.Subject;
                message.Body = emailContent.Text;
                message.BodyEncoding = Encoding.UTF8;
                message.SubjectEncoding = Encoding.UTF8;

                using (SmtpClient smtp = new SmtpClient())
                {
                    smtp.Host = settings.ServerHost;
                    smtp.Port = settings.ServerPort;
                    smtp.Credentials = new NetworkCredential(settings.UserName, settings.Password);
                    smtp.EnableSsl = settings.UseSSL;
                    smtp.Timeout = 5 * 60 * 1000;
                    await smtp.SendMailAsync(message);
                }
            }
        }
    }
}
