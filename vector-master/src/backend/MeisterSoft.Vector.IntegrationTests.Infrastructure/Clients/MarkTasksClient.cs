using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Tasks;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients
{
    public class MarkTasksClient : BaseClient
    {
        public MarkTasksClient(HttpClientFacade client) : base(client, "marktasks")
        {

        }

        public async Task<Response<TaskModel>> CreateMarkTask(CreateMarkTaskModel createMarkTaskModel)
        {
            return await Post<TaskModel>($"", createMarkTaskModel);
        }
    }
}
