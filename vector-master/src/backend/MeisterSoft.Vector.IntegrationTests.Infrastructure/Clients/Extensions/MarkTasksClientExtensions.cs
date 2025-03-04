using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions
{
    public static class MarkTasksClientExtensions
    {
        public static async Task<Response<TaskModel>> CreateMarkTask(this MarkTasksClient markTasksClient, Guid stageMarkId,
            string name = null)
        {
            var createMarkTaskModel = ModelFactory.Create<CreateMarkTaskModel>();
            createMarkTaskModel.StageMarkId = stageMarkId;

            if (name != null)
                createMarkTaskModel.Name = name;

            return await markTasksClient.CreateMarkTask(createMarkTaskModel);
        }

        public static async Task<Response<TaskModel>> CreateMarkTask(this MarkTasksClient markTasksClient, 
            StageMarkModel stageMark, DateTime? startDate = null, DateTime? endDate = null, 
            TaskPerformerModel performer = null)
        {
            var createMarkTaskModel = ModelFactory.Create<CreateMarkTaskModel>();
            createMarkTaskModel.StageMarkId = stageMark.Id;
            if (startDate.HasValue)
                createMarkTaskModel.StartDate = startDate.Value;
            if (endDate.HasValue)
                createMarkTaskModel.EndDate = endDate.Value;
            createMarkTaskModel.Performer = performer;

            return await markTasksClient.CreateMarkTask(createMarkTaskModel);
        }
    }
}
