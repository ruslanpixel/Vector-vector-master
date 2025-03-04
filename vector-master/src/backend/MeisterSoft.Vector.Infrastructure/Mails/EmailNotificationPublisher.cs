using MeisterSoft.Common.Auth.Client.Abstractions.Clients;
using MeisterSoft.Vector.Domain.Entities.Notifications;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Infrastructure.Mails;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public sealed class EmailNotificationPublisher : IEmailNotificationPublisher
    {
        private readonly IEmailContentFactory _emailContentFactory;
        private readonly IUsersClient _usersClient;
        private readonly IEmailSender _emailSender;
        private readonly IMarkTasksRepository _markTasksRepository;
        private readonly IStageMarksRepository _stageMarksRepository;
        private readonly IProjectsRepository _projectsRepository;

        public EmailNotificationPublisher(
            IEmailContentFactory emailContentFactory,
            IUsersClient usersClient,
            IEmailSender emailSender,
            IMarkTasksRepository markTasksRepository,
            IStageMarksRepository stageMarksRepository,
            IProjectsRepository projectsRepository)
        {
            _emailContentFactory = emailContentFactory;
            _usersClient = usersClient;
            _emailSender = emailSender;
            _markTasksRepository = markTasksRepository;
            _stageMarksRepository = stageMarksRepository;
            _projectsRepository = projectsRepository;
        }

        public async Task PublishEmailNotification(Notification notification)
        {
            if (notification.TargetUsers.Any() == false)
            {
                Log.Warning("TargerUser list is empty");
                return;
            }

            var emailContents = new List<EmailContent>();

            switch (notification.Type)
            {
                case NotificationType.YouHasNewTask:
                    {
                        var info = notification.GetInfo<YouHasNewTaskNotificationInfo>();

                        Guid taskId = info.TaskId;
                        Guid whoAssignedUserId = info.WhoAssignedUserId;
                        Guid receiverId = notification.TargetUsers.First().UserId;

                        var receiver = await _usersClient.GetShortUserModel(receiverId);
                        var receiverName = receiver?.DisplayName;
                        string whoAssignedUserName = (await _usersClient.GetShortUserModel(whoAssignedUserId))?.DisplayName;
                        var taskName = await _markTasksRepository.GetTaskName(taskId);

                        if (receiver.Email == null)
                        {
                            Log.Warning($"User '{receiverName}' does not have a email address");
                            break;
                        }

                        var emailContent = _emailContentFactory.ForYouHasNewTask(receiver.Email, receiverName, whoAssignedUserName, taskName);
                        emailContents.Add(emailContent);

                        break;
                    }
                case NotificationType.YouHasNewMark:
                    {
                        var info = notification.GetInfo<YouHasNewMarkNotificationInfo>();

                        Guid stageMarkId = info.StageMarkId;
                        Guid whoCreatedMarkUserId = info.WhoCreatedMarkUserId;
                        Guid[] receiverIds = notification.TargetUsers.Select(targetUser => targetUser.UserId).ToArray();

                        var receivers = await _usersClient.GetShortModelsByIds(receiverIds);
                        string whoAssignedUserName = (await _usersClient.GetShortUserModel(whoCreatedMarkUserId))?.DisplayName;
                        var stageMarkName = await _stageMarksRepository.GetStageMarkName(stageMarkId);

                        foreach (var receiver in receivers)
                        {
                            if (receiver.Email == null)
                            {
                                Log.Warning($"User '{receiver.DisplayName}' does not have a email address");
                                continue;
                            }

                            var emailContent = _emailContentFactory.ForYouHasNewMark(receiver.Email, receiver.DisplayName, whoAssignedUserName, stageMarkName);
                            emailContents.Add(emailContent);
                        }

                        break;
                    }
                case NotificationType.YouHasNewProject:
                    {
                        var info = notification.GetInfo<YouHasNewProjectNotificationInfo>();

                        Guid projectId = info.ProjectId;
                        Guid whoCreatedMarkUserId = info.WhoAssignedUserId;
                        Guid receiverId = notification.TargetUsers.First().UserId;

                        var receiver = await _usersClient.GetShortUserModel(receiverId);
                        string whoAssignedUserName = (await _usersClient.GetShortUserModel(whoCreatedMarkUserId))?.DisplayName;
                        var projectName = await _projectsRepository.GetProjectName(projectId);

                        if (receiver.Email == null)
                        {
                            Log.Warning($"User '{receiver.DisplayName}' does not have a email address");
                            break;
                        }

                        var emailContent = _emailContentFactory.ForYouHasNewProject(receiver.Email, receiver.DisplayName, whoAssignedUserName, projectName);
                        emailContents.Add(emailContent);

                        break;
                    }
            }

            foreach (var emailContent in emailContents)
                await _emailSender.SendEmail(emailContent);
        }
    }
}
