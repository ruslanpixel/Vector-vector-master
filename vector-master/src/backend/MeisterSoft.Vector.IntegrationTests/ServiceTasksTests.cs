using MeisterSoft.Vector.Application.Models.ServiceTasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    //todo: написать больше тестов
    public class ServiceTasksTests : BaseTests
    {
        public ServiceTasksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void CreateServiceTask_CorrectModel_CheckCreatedObjectAndCode()
        {
            var response = await api.ServiceTasks.CreateServiceTask(data.Tasks.serviceTask1);

            Assert.NotEqual(default(Guid), response.Value.Id);
            Assert.Equal(data.Tasks.serviceTask1.Name, response.Value.Name);
            Assert.Equal(data.Tasks.serviceTask1.ShortName, response.Value.ShortName);
            Assert.Equal(data.Tasks.serviceTask1.Description, response.Value.Description);
            Assert.Equal(HttpStatusCode.Created, response.Code);
        }

        [Fact]
        public async void GetServiceTaskById_AfterCreated_CheckExistAndCode()
        {
            ServiceTaskGetModel createdTask = (await api.ServiceTasks.CreateServiceTask(data.Tasks.serviceTask1)).Value;

            var response = await api.ServiceTasks.GetServiceTaskById(createdTask.Id);


            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(createdTask.Id, response.Value.Id);
            Assert.Equal(data.Tasks.serviceTask1.Name, response.Value.Name);
            Assert.Equal(data.Tasks.serviceTask1.ShortName, response.Value.ShortName);
            Assert.Equal(data.Tasks.serviceTask1.Description, response.Value.Description);
        }

        [Fact]
        public async void GetAllServiceTasks_AfterCreatedOne_CheckExistAndCode()
        {
            ServiceTaskGetModel createdTask = (await api.ServiceTasks.CreateServiceTask(data.Tasks.serviceTask1)).Value;

            var response = await api.ServiceTasks.GetAllServiceTasks();

            Assert.Equal(HttpStatusCode.OK, response.Code);

            Assert.Single(response.Value);
            ServiceTaskGetModel receivedTask = response.Value.First();

            Assert.Equal(createdTask.Id, receivedTask.Id);
            Assert.Equal(data.Tasks.serviceTask1.Name, receivedTask.Name);
            Assert.Equal(data.Tasks.serviceTask1.ShortName, receivedTask.ShortName);
            Assert.Equal(data.Tasks.serviceTask1.Description, receivedTask.Description);
        }

        [Fact]
        public async void GetAllServiceTasks_AfterCreatedMany_CheckAllContains()
        {
            ServiceTaskGetModel createdTask1 = (await api.ServiceTasks.CreateServiceTask(data.Tasks.serviceTask1)).Value;
            ServiceTaskGetModel createdTask2 = (await api.ServiceTasks.CreateServiceTask(data.Tasks.serviceTask2)).Value;
            ServiceTaskGetModel createdTask3 = (await api.ServiceTasks.CreateServiceTask(data.Tasks.serviceTask3)).Value;

            IEnumerable<ServiceTaskGetModel> receivedTasks = (await api.ServiceTasks.GetAllServiceTasks()).Value;

            Assert.Equal(3, receivedTasks.Count());
            Assert.Contains(createdTask1.Id, receivedTasks.Select(t => t.Id));
            Assert.Contains(createdTask2.Id, receivedTasks.Select(t => t.Id));
            Assert.Contains(createdTask3.Id, receivedTasks.Select(t => t.Id));
        }
    }
}
