using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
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
    public class FoldersTests : BaseTests
    {
        public FoldersTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void CreateFolder_AsRoot_CheckCodeAndReturnedModel()
        {
            // Arrange
            CreateFolderModel folderToCreate = ModelFactory.Create<CreateFolderModel>();

            // Act
            var response = await api.Folders.CreateFolder(folderToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.Code);
            Assert.NotEqual(Guid.Empty, response.Value.Id);
            Assert.Null(response.Value.ParentId);
            Assert.Equal(folderToCreate.Name, response.Value.Name);
        }

        [Fact]
        public async void CreateFolder_AsChild_CheckCodeAndReturnedModel()
        {
            // Arrange
            CreateFolderModel rootFolderToCreate = ModelFactory.Create<CreateFolderModel>();
            CreateFolderModel childFolderToCreate = ModelFactory.Create<CreateFolderModel>();

            Guid rootFolderId = await api.Folders.CreateFolder(rootFolderToCreate).Id();

            // Act
            var response = await api.Folders.CreateFolder(childFolderToCreate, rootFolderId);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.Code);
            Assert.NotEqual(Guid.Empty, response.Value.Id);
            Assert.Equal(rootFolderId, response.Value.ParentId);
            Assert.Equal(childFolderToCreate.Name, response.Value.Name);
        }

        [Fact]
        public async void CreateFolder_AsRootWithExistingNameOnTheSameLevel_BadRequest()
        {
            // Arrange
            CreateFolderModel folderToCreate = ModelFactory.Create<CreateFolderModel>();
            await api.Folders.CreateFolder(folderToCreate);

            // Act
            ActStarted();
            var response = await api.Folders.CreateFolder(folderToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateFolder_AsChildWithExistingNameOnTheSameLevel_BadRequest()
        {
            // Arrange
            CreateFolderModel rootFolderToCreate = ModelFactory.Create<CreateFolderModel>();
            CreateFolderModel childFolderToCreate = ModelFactory.Create<CreateFolderModel>();

            Guid rootFolderId = await api.Folders.CreateFolder(rootFolderToCreate).Id();
            await api.Folders.CreateFolder(childFolderToCreate, rootFolderId);

            // Act
            ActStarted();
            var response = await api.Folders.CreateFolder(childFolderToCreate, rootFolderId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateFolder_ParentHasMarks_BadRequest()
        {
            // Arrange
            CreateFolderModel rootFolderToCreate = ModelFactory.Create<CreateFolderModel>();
            CreateFolderModel childFolderToCreate = ModelFactory.Create<CreateFolderModel>();

            Guid rootFolderId = await api.Folders.CreateFolder(rootFolderToCreate).Id();
            await api.Marks.CreateMark(rootFolderId);

            // Act
            ActStarted();
            var response = await api.Folders.CreateFolder(childFolderToCreate, rootFolderId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateFolder_UniqueNameOnTheSameLevel_NoContent()
        {
            // Arrange
            CreateFolderModel folderToCreate = ModelFactory.Create<CreateFolderModel>();
            UpdateFolderModel folderToUpdate = folderToCreate.ToUpdate();
            folderToUpdate.Name = $"{nameof(CreateFolderModel)}.{nameof(CreateFolderModel.Name)}[{Guid.NewGuid()}]";

            Guid folderId = await api.Folders.CreateFolder(folderToCreate).Id();

            // Act
            var response = await api.Folders.UpdateFolder(folderId, folderToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void UpdateFolder_ExistingNameOnTheSameLevel_BadRequest()
        {
            // Arrange
            CreateFolderModel folderToCreate1 = ModelFactory.Create<CreateFolderModel>();
            CreateFolderModel folderToCreate2 = ModelFactory.Create<CreateFolderModel>();
            UpdateFolderModel folderToUpdate = folderToCreate2.ToUpdate();
            folderToUpdate.Name = $"{nameof(CreateFolderModel)}.{nameof(CreateFolderModel.Name)}[{Guid.NewGuid()}]";

            await api.Folders.CreateFolder(folderToCreate1);
            Guid folderId = await api.Folders.CreateFolder(folderToCreate2).Id();

            folderToUpdate.Name = folderToCreate1.Name;

            // Act
            ActStarted();
            var response = await api.Folders.UpdateFolder(folderId, folderToUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void DeleteFolder_NotHasSubFoldersAndMarks_NoContent()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();

            // Act
            var response = await api.Folders.DeleteFolder(folderId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteFolder_HasSubFolders_BadRequest()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid subFolderId = await api.Folders.CreateFolder(folderId).Id();

            // Act
            ActStarted();
            var response = await api.Folders.DeleteFolder(folderId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void DeleteFolder_HasMarks_BadRequest()
        {
            // Arrange
            CreateMarkModel markToCreate = ModelFactory.Create<CreateMarkModel>();

            Guid folderId = await api.Folders.CreateFolder().Id();
            await api.Marks.CreateMark(folderId, markToCreate);

            // Act
            ActStarted();
            var response = await api.Folders.DeleteFolder(folderId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void DeleteFolder_HasDeletedSubFolders_NoContent()
        {
            // Arrange
            CreateFolderModel folderToCreate = ModelFactory.Create<CreateFolderModel>();
            CreateFolderModel subFolderToCreate = ModelFactory.Create<CreateFolderModel>();

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid subFolderId = await api.Folders.CreateFolder(folderId).Id();

            await api.Folders.DeleteFolder(subFolderId);

            // Act
            var response = await api.Folders.DeleteFolder(folderId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void DeleteFolder_HasDeletedMarks_NoContent()
        {
            // Arrange
            CreateMarkModel markToCreate = ModelFactory.Create<CreateMarkModel>();

            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId, markToCreate).Id();
            await api.Marks.DeleteMark(markId);

            // Act
            var response = await api.Folders.DeleteFolder(folderId);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async void GetFolderById_AfterCreated_CheckCodeAndReturnedModel()
        {
            // Arrange
            var createdFolder = await api.Folders.CreateFolder().Value();

            // Act
            var response = await api.Folders.GetFolderById(createdFolder.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(createdFolder.Id, response.Value.Id);
            Assert.Equal(createdFolder.Name, response.Value.Name);
            Assert.Equal(createdFolder.ParentId, response.Value.ParentId);
        }

        [Fact]
        public async void GetFolderById_AfterDeleted_CheckCodeAndReturnedModel()
        {
            // Arrange
            var createdFolder = await api.Folders.CreateFolder().Value();
            await api.Folders.DeleteFolder(createdFolder.Id);

            // Act
            var response = await api.Folders.GetFolderById(createdFolder.Id);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(createdFolder.Id, response.Value.Id);
            Assert.Equal(createdFolder.Name, response.Value.Name);
            Assert.Equal(createdFolder.ParentId, response.Value.ParentId);
        }

        [Fact]
        public async void GetTree_AfterCreatedFolderSubFolderAndMark_CheckContaionsAllIdsFoldersAndMarksProperties()
        {
            // Arrange
            CreateFolderModel folderToCreate = ModelFactory.Create<CreateFolderModel>();
            CreateFolderModel subFolderToCreate = ModelFactory.Create<CreateFolderModel>();
            CreateMarkModel markToCreate = ModelFactory.Create<CreateMarkModel>();

            Guid createdFolderId = await api.Folders.CreateFolder(folderToCreate).Id();
            Guid createdSubFolderId = await api.Folders.CreateFolder(subFolderToCreate, createdFolderId).Id();

            Guid createdMarkId = await api.Marks.CreateMark(createdSubFolderId, markToCreate).Id();

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var tree = response.Value;

            Assert.Single(tree);
            Assert.Equal(createdFolderId, tree.First().Id);
            Assert.Equal(folderToCreate.Name, tree.First().Name);
            Assert.Single(tree.First().Children);
            Assert.Equal(createdSubFolderId, tree.First().Children.First().Id);
            Assert.Equal(subFolderToCreate.Name, tree.First().Children.First().Name);
            Assert.Single(tree.First().Children.First().Marks);
            Assert.Equal(createdMarkId, tree.First().Children.First().Marks.First().Id);
            Assert.Equal(markToCreate.Title, tree.First().Children.First().Marks.First().Title);
            Assert.Equal(markToCreate.Description, tree.First().Children.First().Marks.First().Description);
        }

        [Fact]
        public async void GetTree_AfterDeletedFoldesAndMarks_CheckNotContainsDeletedFoldersAndMarks()
        {
            // Arrange
            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            Guid createdFolderToDeleteId = await api.Folders.CreateFolder(createdFolderId).Id();
            Guid createdSubFolderId = await api.Folders.CreateFolder(createdFolderId).Id();
            Guid createdSubFolderToDeleteId = await api.Folders.CreateFolder(createdFolderId).Id();

            Guid createdMarkId = await api.Marks.CreateMark(createdSubFolderId).Id();
            Guid createdMarkToDeleteId = await api.Marks.CreateMark(createdSubFolderId).Id();

            await api.Folders.DeleteFolder(createdFolderToDeleteId);
            await api.Folders.DeleteFolder(createdSubFolderToDeleteId);
            await api.Marks.DeleteMark(createdMarkToDeleteId);

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var tree = response.Value;

            Assert.Single(tree);
            Assert.Equal(createdFolderId, tree.First().Id);
            Assert.Single(tree.First().Children);
            Assert.Equal(createdSubFolderId, tree.First().Children.First().Id);
            Assert.Single(tree.First().Children.First().Marks);
            Assert.Equal(createdMarkId, tree.First().Children.First().Marks.First().Id);
        }

        [Fact]
        public async void GetTree_AfterCreatedStageMark_CheckStagesCount()
        {
            // Arrange
            const int expectedStagesCount = 1;

            CreateMarkModel markToCreate = ModelFactory.Create<CreateMarkModel>();

            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            Guid createdSubFolderId = await api.Folders.CreateFolder(createdFolderId).Id();

            Guid createdMarkId = await api.Marks.CreateMark(createdSubFolderId).Id();

            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, createdMarkId).Id();

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var tree = response.Value;

            Assert.Equal(expectedStagesCount, tree.First().Children.First().Marks.First().StageMarksCount);
        }

        [Fact]
        public async void GetTree_AfterDeletedStageMark_CheckStagesCount()
        {
            // Arrange
            const int expectedStagesCount = 0;

            Guid createdFolderId = await api.Folders.CreateFolder().Id();
            Guid createdSubFolderId = await api.Folders.CreateFolder(createdFolderId).Id();

            Guid createdMarkId = await api.Marks.CreateMark(createdSubFolderId).Id();

            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, createdMarkId).Id();
            await api.StageMarks.DeleteStageMark(stageMarkId);

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var tree = response.Value;

            Assert.Equal(expectedStagesCount, tree.First().Children.First().Marks.First().StageMarksCount);
        }

        [Fact]
        public async void GetTree_WithoutPartsOnMark_PartsEmptyArray()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var tree = response.Value;

            var partMarkNode = tree.First().Marks.First().Parts;

            Assert.Empty(partMarkNode);
        }

        [Fact]
        public async void GetTree_WithPartsOnMark_PartContainsAndAllFieldsEqualTo()
        {
            // Arrange
            const int expectedStageMarksCount = 1;
            const int expectedTemplateTasksCount = 1;


            Guid folderId = await api.Folders.CreateFolder().Id();
            var mark = await api.Marks.CreateMark(folderId).Value();

            var partMark = await api.Marks.AddPartMark(mark.Id).Value();

            await api.TemplateTasks.CreateTemplateTask(partMark.Id).Id();
            await api.Marks.SetOrderByMark(partMark.Id, new Guid[] { Guid.NewGuid() });

            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageMarkId = await api.Stages.CreateStageMark(stageId, partMark.Id).Id();

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var tree = response.Value;

            var partMarkNodes = tree.First().Marks.First().Parts;

            Assert.Single(partMarkNodes);

            var partMarkNode = partMarkNodes.First();

            Assert.Equal(partMark.Id, partMarkNode.Id);
            Assert.Equal(partMark.Index, partMarkNode.Index);
            Assert.Equal($"{mark.Title} 1", partMarkNode.Name);
            Assert.Equal(mark.Description, partMarkNode.Description);
            Assert.Equal(expectedStageMarksCount, partMarkNode.StageMarksCount);
            Assert.Equal(expectedTemplateTasksCount, partMarkNode.TemplateTasksCount);
        }

        [Fact]
        public async void GetTree_WithDeletedPartsOnMark_PartNotContains()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            Guid partMarkId = await api.Marks.AddPartMark(markId).Id();
            await api.Marks.DeleteLastPartMark(markId);

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            var tree = response.Value;

            var partMarkNodes = tree.First().Marks.First().Parts;

            Assert.DoesNotContain(partMarkId, partMarkNodes.Select(n => n.Id));
        }

        [Fact]
        public async void GetTree_WithPartsOnMark_PartsNotContainsInFolder()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            Guid partMarkId = await api.Marks.AddPartMark(markId).Id();

            // Act
            var response = await api.Folders.GetTree();

            // Assert
            var tree = response.Value;

            var markIds = tree.First().Marks.Select(m => m.Id);

            Assert.DoesNotContain(partMarkId, markIds);
        }
    }
}
