using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Infrastructure.Mails
{
    public interface IEmailContentFactory
    {
        EmailContent ForYouHasNewProject(string email, string displayName, string whoAssignedUserName, string projectName);
        EmailContent ForYouHasNewMark(string email, string displayName, string whoAssignedUserName, string stageMarkName);
        EmailContent ForYouHasNewTask(string email, string displayName, string whoAssignedUserName, string taskName);
    }
}
