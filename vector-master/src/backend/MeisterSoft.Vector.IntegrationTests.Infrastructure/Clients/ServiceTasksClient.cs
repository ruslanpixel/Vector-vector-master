using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.ServiceTasks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class ServiceTasksClient : BaseClient
    {
        public ServiceTasksClient(HttpClientFacade client) : base(client, "serviceTasks")
        {

        }

        public async Task<Response<ServiceTaskGetModel>> CreateServiceTask(ServiceTaskPostModel createServiceTaskModel)
        {
            return await Post<ServiceTaskGetModel>($"", createServiceTaskModel);
        }

        public async Task<Response<ServiceTaskGetModel>> GetServiceTaskById(Guid serviceTaskId)
        {
            return await Get<ServiceTaskGetModel>($"{serviceTaskId}");
        }

        public async Task<Response<ServiceTaskGetModel[]>> GetAllServiceTasks()
        {
            return await Get<ServiceTaskGetModel[]>($"");
        }
    }
}
