using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Infrastructure.Mails
{
    public class EmailContentFactory : IEmailContentFactory
    {
        public EmailContent ForYouHasNewProject(string email, string displayName, string whoAssignedUserName, string projectName)
        {
            return new EmailContent
            {
                Receivers = new[] { email },
                Subject = "У вас есть новый проект",
                Text = $"Здравствуйте, {displayName}!" + Environment.NewLine +
                    $"Ваш руководитель {whoAssignedUserName} отметил вас как главного инженера на проекте \"{projectName}\"" + Environment.NewLine +
                    Environment.NewLine +
                    "С уважением, Vector."
            };
        }

        public EmailContent ForYouHasNewMark(string email, string displayName, string whoAssignedUserName, string stageMarkName)
        {
            return new EmailContent
            {
                Receivers = new[] { email },
                Subject = "У вас есть новое задание",
                Text = $"Здравствуйте, {displayName}!" + Environment.NewLine +
                             $"Главный инженер проекта {whoAssignedUserName} создал задание \"{stageMarkName}\"" + Environment.NewLine +
                             Environment.NewLine +
                             "С уважением, Vector."
            };
        }

        public EmailContent ForYouHasNewTask(string email, string displayName, string whoAssignedUserName, string taskName)
        {
            return new EmailContent
            {
                Receivers = new[] { email },
                Subject = "На вас назначена новая задача",
                Text = $"Здравствуйте, {displayName}!" + Environment.NewLine +
                           $"Руководитель подразделения {whoAssignedUserName} назначил на вас задачу \"{taskName}\"" + Environment.NewLine +
                           Environment.NewLine +
                           "С уважением, Vector."
            };
        }
    }
}
