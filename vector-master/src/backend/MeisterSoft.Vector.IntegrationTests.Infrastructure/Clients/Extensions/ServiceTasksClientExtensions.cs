using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.ServiceTasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class ServiceTasksClientExtensions
    {
        public static async Task<Response<ServiceTaskGetModel>> CreateServiceTask(this ServiceTasksClient serviceTasksClient)
        {
            ServiceTaskPostModel serviceTask = ModelFactory.Create<ServiceTaskPostModel>();

            return await serviceTasksClient.CreateServiceTask(serviceTask);
        }
    }
}
