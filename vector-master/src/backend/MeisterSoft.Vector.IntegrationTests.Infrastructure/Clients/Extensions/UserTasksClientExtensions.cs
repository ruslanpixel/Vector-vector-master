using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class UserTasksClientExtensions
    {
        public static async Task<Response> SetPlannedTime(this UserTasksClient userTasksClient,
            TaskModel task, TestUser user, int minutes, DateTime date)
        {
            return await userTasksClient.SetMultiplePlannedTime(new MultipleTimeModel
            {
                TaskId = task.Id,
                UserId = user.Id,
                Minutes = minutes,
                Days = new DateTime[] { date }
            });
        }

        public static async Task<Response> SetPlannedTime(this UserTasksClient userTasksClient,
            PlannedTimeModel plannedTimeModel)
        {
            return await userTasksClient.SetMultiplePlannedTime(new MultipleTimeModel
            {
                TaskId = plannedTimeModel.TaskId,
                UserId = plannedTimeModel.UserId,
                Minutes = plannedTimeModel.Minutes,
                Days = new DateTime[] { plannedTimeModel.Date.Value }
            });
        }

        public static async Task<Response> SetActualTime(this UserTasksClient userTasksClient,
            TaskModel task, TestUser user, Guid userTaskId, int minutes, DateTime date)
        {
            return await userTasksClient.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = task.Id,
                UserId = user.Id,
                Minutes = minutes,
                UserTaskId = userTaskId,
                Days = new DateTime[] { date }
            });
        }

        public static async Task<Response> SetActualTime(this UserTasksClient userTasksClient,
            ActualTimePostModel actualTimeModel)
        {
            return await userTasksClient.SetMultipleActualTime(new MultipleTimeModel
            {
                TaskId = actualTimeModel.TaskId,
                UserId = actualTimeModel.UserId,
                Minutes = actualTimeModel.Minutes,
                UserTaskId = actualTimeModel.UserTaskId,
                Days = new DateTime[] { actualTimeModel.Date.Value }
            });
        }

        public static async Task<Response<Guid>> AttachUserToTask(this UserTasksClient userTasksClient, Guid userId,
            Guid taskId)
        {
            return await userTasksClient.AttachUserToTask(new UserTaskTeamModel
            {
                TaskId = taskId,
                UserId = userId
            });
        }

        public static async Task<Response<Guid>> AttachUserToTask(this UserTasksClient userTasksClient, TestUser user,
            TaskModel task)
        {
            return await userTasksClient.AttachUserToTask(new UserTaskTeamModel
            {
                TaskId = task.Id,
                UserId = user.Id
            });
        }

        public static async Task<Response> DetachUserFromTask(this UserTasksClient userTasksClient, Guid userId,
            Guid taskId)
        {
            return await userTasksClient.DetachUserFromTask(new UserTaskModel
            {
                TaskId = taskId,
                UserId = userId
            });
        }

        public static async Task<Response> DetachUserFromTask(this UserTasksClient userTasksClient, TestUser user,
            TaskModel task)
        {
            return await userTasksClient.DetachUserFromTask(new UserTaskModel
            {
                TaskId = task.Id,
                UserId = user.Id
            });
        }

        public static async Task<Response> ChangeUserTaskStatus(this UserTasksClient userTasksClient, Guid taskId,
            UserTaskStatus status, string message)
        {
            return await userTasksClient.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = taskId,
                Status = status,
                Message = message
            });
        }

        public static async Task<Response> ChangeUserTaskStatus(this UserTasksClient userTasksClient, TaskModel task,
            UserTaskStatus status, string message)
        {
            return await userTasksClient.ChangeUserTaskStatus(new ChangeUserTaskStatusModel
            {
                TaskId = task.Id,
                Status = status,
                Message = message
            });
        }

        public static async Task<Response> ChangeAttachedUser(this UserTasksClient userTasksClient, Guid userId,
            Guid taskId)
        {
            return await userTasksClient.ChangeAttachedUser(new UserTaskTeamModel
            {
                TaskId = taskId,
                UserId = userId
            });
        }
    }
}
