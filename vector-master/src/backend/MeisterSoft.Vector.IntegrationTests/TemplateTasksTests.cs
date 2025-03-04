using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class TemplateTasksTests : BaseTests, IAsyncLifetime
    {
        private Guid folderId;
        private Guid markId;

        public TemplateTasksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);
            folderId = await api.Folders.CreateFolder().Id();
            markId = await api.Marks.CreateMark(folderId).Id();
        }

        [Fact]
        public async void GetTemplateTaskById_AfterCreated_CheckModel()
        {
            // Arrange
            var templateTask = await api.TemplateTasks.CreateTemplateTask(markId).Value();

            // Act
            var response = await api.TemplateTasks.GetTemplateTaskById(templateTask.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(templateTask.Name, response.Value.Name);
        }

        [Fact]
        public async void GetTemplateTaskById_AfterUpdated_CheckModel()
        {
            // Arrange
            var templateTask = await api.TemplateTasks.CreateTemplateTask(markId).Value();

            var updateTemplateTask = ModelFactory.Create<UpdateTemplateTaskModel>();
            await api.TemplateTasks.UpdateTemplateTask(templateTask.Id,
                updateTemplateTask);

            // Act
            var response = await api.TemplateTasks.GetTemplateTaskById(templateTask.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(updateTemplateTask.Name, response.Value.Name);
            Assert.Equal(updateTemplateTask.CompletionPercentage, response.Value.CompletionPercentage);
            Assert.Equal(updateTemplateTask.ManHours, response.Value.ManHours);
        }

        [Fact]
        public async void CreateTemplateTask_NormalModel_CreatedAndCheckModel()
        {
            // Arrange
            var templateTask = ModelFactory.Create<CreateTemplateTaskModel>();
            templateTask.MarkId = markId;

            // Act
            var response = await api.TemplateTasks.CreateTemplateTask(templateTask);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.Code);
            Assert.NotEqual(Guid.Empty, response.Value.Id);
            Assert.Equal(templateTask.Name, response.Value.Name);
            Assert.Equal(templateTask.MarkId, response.Value.MarkId);
            Assert.Equal(templateTask.CompletionPercentage, response.Value.CompletionPercentage);
            Assert.Equal(templateTask.ManHours, response.Value.ManHours);
        }

        [Fact]
        public async void UpdateTemplateTask_NormalModel_Updated()
        {
            // Arrange
            var templateTask = await api.TemplateTasks.CreateTemplateTask(markId).Value();

            // Act
            var updateTemplateTask = ModelFactory.Create<UpdateTemplateTaskModel>();
            var response = await api.TemplateTasks.UpdateTemplateTask(templateTask.Id, updateTemplateTask);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteTemplateTask_Exists_Deleted()
        {
            // Arrange
            Guid templateTaskId = await api.TemplateTasks.CreateTemplateTask(markId).Id();

            // Act
            var response = await api.TemplateTasks.DeleteTemplateTask(templateTaskId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }
    }
}
