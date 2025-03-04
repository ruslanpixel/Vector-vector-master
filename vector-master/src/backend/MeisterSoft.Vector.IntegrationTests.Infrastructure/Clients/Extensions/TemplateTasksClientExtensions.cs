using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class TemplateTasksClientExtensions
    {
        public static async Task<Response<TemplateTaskModel>> CreateTemplateTask(
            this TemplateTasksClient templateTaskClient, Guid markId)
        {
            var templateTask = ModelFactory.Create<CreateTemplateTaskModel>();
            templateTask.MarkId = markId;

            return await templateTaskClient.CreateTemplateTask(templateTask);
        }
    }
}
