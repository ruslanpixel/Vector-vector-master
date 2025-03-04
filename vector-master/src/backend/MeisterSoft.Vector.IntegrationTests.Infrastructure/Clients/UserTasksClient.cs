using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Models.UserTasks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class UserTasksClient : BaseClient
    {
        public UserTasksClient(HttpClientFacade client) : base(client, "userTasks")
        {

        }

        public async Task<Response> SetMultiplePlannedTime(MultipleTimeModel multipleTimeModel)
        {
            return await Post($"multiple-planned-time", multipleTimeModel);
        }

        public async Task<Response> SetMultipleActualTime(MultipleTimeModel multipleTimeModel)
        {
            return await Post($"multiple-actual-time", multipleTimeModel);
        }

        public async Task<Response> SetMultipleStatus(MultipleStatusModel multipleStatusModel)
        {
            return await Post($"multiple-status", multipleStatusModel);
        }

        public async Task<Response<Guid>> AttachUserToTask(UserTaskTeamModel userTaskModel)
        {
            return await Post<Guid>($"attach-user", userTaskModel);
        }

        public async Task<Response> ChangeAttachedUser(UserTaskTeamModel userTaskModel)
        {
            return await Post($"change-attached-user", userTaskModel);
        }

        public async Task<Response> DetachUserFromTask(UserTaskModel userTaskModel)
        {
            return await Post($"detach-user", userTaskModel);
        }

        public async Task<Response> ChangeUserTaskStatus(ChangeUserTaskStatusModel changeUserTaskStatusModel)
        {
            return await Post($"status", changeUserTaskStatusModel);
        }

        public async Task<Response<UserTaskStatusModel>> GetUserTaskStatus(Guid taskId, Guid userId)
        {
            return await Get<UserTaskStatusModel>($"status?taskId={taskId}&userId={userId}");
        }
    }
}
