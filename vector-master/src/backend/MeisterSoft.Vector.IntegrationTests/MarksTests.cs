using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Net;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class MarksTests : BaseTests
    {
        public MarksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void GetAll_AfterCreatedMarks_MarksContains()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            Guid createdMarkId1 = await api.Marks.CreateMark(createdFolderId).Id();
            Guid createdMarkId2 = await api.Marks.CreateMark(createdFolderId).Id();

            //Act
            var response = await api.Marks.GetAll();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(2, response.Value.Count());
            Assert.Contains(createdMarkId1, response.Value.Select(mark => mark.Id));
            Assert.Contains(createdMarkId2, response.Value.Select(mark => mark.Id));
        }

        [Fact]
        public async void GetAll_AfterDeletedMark_DeletedMarkDoesntContains()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            Guid createdMarkId1 = await api.Marks.CreateMark(createdFolderId).Id();
            Guid createdMarkId2 = await api.Marks.CreateMark(createdFolderId).Id();
            await api.Marks.DeleteMark(createdMarkId2);

            //Act
            var response = await api.Marks.GetAll();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Single(response.Value);
            Assert.Contains(createdMarkId1, response.Value.Select(mark => mark.Id));
            Assert.DoesNotContain(createdMarkId2, response.Value.Select(mark => mark.Id));
        }

        [Fact]
        public async void GetMarkById_AfterCreated_CheckModel()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();

            var createdMark = await api.Marks.CreateMark(createdFolderId).Value();

            //Act
            var response = await api.Marks.GetMarkById(createdMark.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(createdMark.Id, response.Value.Id);
            Assert.Equal(createdMark.Title, response.Value.Title);
            Assert.Equal(createdMark.Description, response.Value.Description);
            Assert.Equal(createdMark.FolderId, response.Value.FolderId);
        }

        [Fact]
        public async void GetMarkById_AfterDeleted_CheckModel()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();

            var createdMark = await api.Marks.CreateMark(createdFolderId).Value();
            await api.Marks.DeleteMark(createdMark.Id);

            //Act
            var response = await api.Marks.GetMarkById(createdMark.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(createdMark.Id, response.Value.Id);
            Assert.Equal(createdMark.Title, response.Value.Title);
            Assert.Equal(createdMark.Description, response.Value.Description);
            Assert.Equal(createdMark.FolderId, response.Value.FolderId);
        }

        [Fact]
        public async void CreateMark_Normal_CheckCodeAndModel()
        {
            // Arrange
            CreateMarkModel markToCreate = ModelFactory.Create<CreateMarkModel>();

            Guid createdFolderId = await api.Folders.CreateFolder().Id();

            //Act
            var response = await api.Marks.CreateMark(createdFolderId, markToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.Code);
            Assert.NotEqual(Guid.Empty, response.Value.Id);
            Assert.Equal(markToCreate.Title, response.Value.Title);
            Assert.Equal(markToCreate.Description, response.Value.Description);
            Assert.Equal(createdFolderId, response.Value.FolderId);
        }

        [Fact]
        public async void CreateMark_ParentHasMarkWithSameTitle_BadRequest()
        {
            // Arrange
            CreateMarkModel firstMarkToCreate = ModelFactory.Create<CreateMarkModel>();
            CreateMarkModel markWithSomeTitleToCreate = firstMarkToCreate;

            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            await api.Marks.CreateMark(createdFolderId, firstMarkToCreate);

            //Act
            ActStarted();
            var response = await api.Marks.CreateMark(createdFolderId, markWithSomeTitleToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateMark_ParentFolderHasSubFolders_BadRequest()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            await api.Folders.CreateFolder(createdFolderId);

            //Act
            ActStarted();
            var response = await api.Marks.CreateMark(createdFolderId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateMark_AfterCreated_CheckCode()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            var createdMark = await api.Marks.CreateMark(createdFolderId).Value();

            UpdateMarkModel markToUpdate = createdMark.ToUpdate();

            //Act
            var response = await api.Marks.UpdateMark(createdMark.Id, markToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void UpdateMark_AfterCreated_CheckGetByIdModel()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            var createdMark = await api.Marks.CreateMark(createdFolderId).Value();

            UpdateMarkModel markToUpdate = createdMark.ToUpdate();

            //Act
            await api.Marks.UpdateMark(createdMark.Id, markToUpdate);

            // Assert
            var updatedMark = await api.Marks.GetMarkById(createdMark.Id).Value();
            Assert.Equal(createdMark.Id, updatedMark.Id);
            Assert.Equal(createdMark.FolderId, updatedMark.FolderId);
            Assert.Equal(markToUpdate.Title, updatedMark.Title);
            Assert.Equal(markToUpdate.Description, updatedMark.Description);
        }

        [Fact]
        public async void DeleteMark_EmptyMark_CheckCode()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            var createdMark = await api.Marks.CreateMark(createdFolderId).Value();

            //Act
            var response = await api.Marks.DeleteMark(createdMark.Id);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteMark_HasStageMarks_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, markId).Id();

            //Act
            ActStarted();
            var response = await api.Marks.DeleteMark(markId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }


        [Fact]
        public async void DeleteMark_HasPartMarks_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            await api.Marks.AddPartMark(markId);

            //Act
            ActStarted();
            var response = await api.Marks.DeleteMark(markId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void DeleteMark_HasPartMarks_NoContent()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            await api.Marks.AddPartMark(markId);
            await api.Marks.DeleteLastPartMark(markId);
            //Act
            var response = await api.Marks.DeleteMark(markId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void GetAllTemplateTasks_AfterCreatedTemplateTasks_CheckCodeAndAllReceived()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            Guid templateTaskId1 = await api.TemplateTasks.CreateTemplateTask(markId).Id();
            Guid templateTaskId2 = await api.TemplateTasks.CreateTemplateTask(markId).Id();

            // Act
            var templateTasks = await api.Marks.GetAllTemplateTasks(markId);

            // Assert
            Assert.Equal(2, templateTasks.Count());
            Assert.Contains(templateTaskId1, templateTasks.Select(tt => tt.Id));
            Assert.Contains(templateTaskId2, templateTasks.Select(tt => tt.Id));
        }

        [Fact]
        public async void SetOrderByMark_AnyIds_NoContent()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            var order = new Guid[] { Guid.NewGuid(), Guid.NewGuid() };

            // Act
            var response = await api.Marks.SetOrderByMark(markId, order);

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void SetOrderByMark_EmptyIdsList_NoContent()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            var order = new Guid[] { };

            // Act
            var response = await api.Marks.SetOrderByMark(markId, order);

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async void GetOrderByMark_NotSet_ReturnedNull()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            // Act
            var order = await api.Marks.GetOrderByMark(markId);

            // Assert
            Assert.Null(order);
        }

        [Fact]
        public async void GetOrderByMark_AfterSetAnyIds_ReturnedTheseIds()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            var order = new Guid[] { Guid.NewGuid(), Guid.NewGuid() };
            await api.Marks.SetOrderByMark(markId, order);

            // Act
            var recivedOrder = await api.Marks.GetOrderByMark(markId);

            // Assert
            Assert.Equal(order.Length, recivedOrder.Length);
            Assert.Equal(order[0], recivedOrder[0]);
            Assert.Equal(order[1], recivedOrder[1]);
        }

        [Fact]
        public async void GetOrderByMark_AfterSetEmptyIdsList_ReturnedEmptyList()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            var order = new Guid[] { };
            await api.Marks.SetOrderByMark(markId, order);

            // Act
            var recivedOrder = await api.Marks.GetOrderByMark(markId);

            // Assert
            Assert.Empty(recivedOrder);
        }

        [Fact]
        public async void GetOrderByMark_AfterManySetIds_ReturnedLastSetIds()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            var order = new Guid[] { Guid.NewGuid(), Guid.NewGuid() };
            await api.Marks.SetOrderByMark(markId, order);

            var newOrder = new Guid[] { Guid.NewGuid(), Guid.NewGuid() };
            await api.Marks.SetOrderByMark(markId, newOrder);

            // Act
            var recivedOrder = await api.Marks.GetOrderByMark(markId);

            // Assert
            Assert.Equal(order.Length, recivedOrder.Length);
            Assert.Equal(newOrder[0], recivedOrder[0]);
            Assert.Equal(newOrder[1], recivedOrder[1]);
        }
    }
}
