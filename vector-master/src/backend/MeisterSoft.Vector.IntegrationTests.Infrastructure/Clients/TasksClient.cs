using MeisterSoft.Common.Extensions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Iterations;
using MeisterSoft.Vector.Application.Models.Tasks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class TasksClient : BaseClient
    {
        public TasksClient(HttpClientFacade client) : base(client, "tasks")
        {

        }

        public async Task<Response<TaskModel[]>> GetAllTasks(Guid stageId)
        {
            return await Get<TaskModel[]>($"{stageId}/tasks");
        }

        public async Task<Response<TaskDetailModel>> GetTaskDetail(Guid taskId)
        {
            return await Get<TaskDetailModel>($"{taskId}/detail");
        }

        public async Task<Response<IterationListModel[]>> GetIterations(Guid taskId)
        {
            return await Get<IterationListModel[]>($"{taskId}/iterations");
        }

        public async Task<Response> UpdateTask(Guid taskId, CreateStageTaskModel updateTaskModel)
        {
            return await Put($"{taskId}", updateTaskModel);
        }

        public async Task<Response> DeleteTask(Guid taskId)
        {
            return await Delete($"{taskId}");
        }

        public async Task<Response<TaskHistoryItemModel[]>> GetTaskHistory(Guid taskId)
        {
            return await Get<TaskHistoryItemModel[]>($"{taskId}/history");
        }

        public async Task<Response<TaskDatesModel>> GetDates(Guid markTaskId)
        {
            return await Get<TaskDatesModel>($"{markTaskId}/dates");
        }
    }
}
