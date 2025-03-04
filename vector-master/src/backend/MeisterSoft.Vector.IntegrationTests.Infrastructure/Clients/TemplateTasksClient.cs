using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public sealed class TemplateTasksClient : BaseClient
    {
        public TemplateTasksClient(HttpClientFacade client) : base(client, "templateTasks")
        {

        }

        public async Task<Response<TemplateTaskModel>> GetTemplateTaskById(Guid templateTaskId)
        {
            return await Get<TemplateTaskModel>($"{templateTaskId}");
        }

        public async Task<Response<TemplateTaskModel>> CreateTemplateTask(
            CreateTemplateTaskModel createTemplateTaskModel)
        {
            return await Post<TemplateTaskModel>($"", createTemplateTaskModel);
        }

        public async Task<Response> UpdateTemplateTask(Guid templateTaskId,
            UpdateTemplateTaskModel updateTemplateTaskModel)
        {
            return await Put($"{templateTaskId}", updateTemplateTaskModel);
        }

        public async Task<Response> DeleteTemplateTask(Guid templateTaskId)
        {
            return await Delete($"{templateTaskId}");
        }
    }
}
