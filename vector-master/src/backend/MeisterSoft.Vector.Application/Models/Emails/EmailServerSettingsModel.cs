using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MeisterSoft.Vector.Application.Models.Emails
{
    public class EmailServerSettingsModel
    {
        [Required]
        public string ServerHost { get; set; }

        [Required]
        public int ServerPort { get; set; }

        public bool UseSSL { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string SenderEmail { get; set; }

        public string TopicPrefix { get; set; }

        public EmailServerSettingsModel Clone()
        {
            return new EmailServerSettingsModel
            {
                ServerHost = ServerHost,
                ServerPort = ServerPort,
                UseSSL = UseSSL,
                UserName = UserName,
                Password = Password,
                SenderEmail = SenderEmail,
                TopicPrefix = TopicPrefix
            };
        }
    }
}
