using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class TasksClientExtensions
    {
        public static async Task<Response<TaskDetailModel>> GetTaskDetail(this TasksClient tasksClient, TaskModel task)
        {
            return await tasksClient.GetTaskDetail(task.Id);
        }
    }
}
