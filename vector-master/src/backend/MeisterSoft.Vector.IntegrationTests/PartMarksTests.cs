using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class PartMarksTests : BaseTests
    {
        public PartMarksTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task AddPartToMark_MarkHasDeletedTemplateTask_TemplateTasksNotCopied()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid templateTasksId = await api.TemplateTasks.CreateTemplateTask(markId).Id();
            await api.TemplateTasks.DeleteTemplateTask(templateTasksId);

            // Act
            Guid partMarkId = await api.Marks.AddPartMark(markId).Id();

            // Assert
            var templateTasks = await api.Marks.GetAllTemplateTasks(partMarkId);

            Assert.Empty(templateTasks);
        }

        [Fact]
        public async Task AddFirstPartToMark_OKAndModelNormal()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            // Act
            var response = await api.Marks.AddPartMark(markId);

            // Assert
            ResponseAssert.Ok(response);

            var partMark = response.Value;

            Assert.Equal(folderId, partMark.FolderId);
            Assert.NotEqual(Guid.Empty, partMark.Id);
            Assert.Equal(0, partMark.Index);
            Assert.Equal(markId, partMark.MarkId);
        }

        [Fact]
        public async Task AddPartToMark_9_Added()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            for (int i = 0; i < 9; i++)
                await api.Marks.AddPartMark(markId);

            // Act
            var response = await api.Marks.AddPartMark(markId);

            // Assert
            ResponseAssert.Ok(response);
        }

        [Fact]
        public async Task AddPartToMark_10_Error()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            for (int i = 0; i < 10; i++)
                await api.Marks.AddPartMark(markId);

            // Act
            ActStarted();
            var response = await api.Marks.AddPartMark(markId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task AddPartsToMark_Many_IndexIncreased()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            // Act
            var partMark1 = await api.Marks.AddPartMark(markId).Value();
            var partMark2 = await api.Marks.AddPartMark(markId).Value();
            var partMark3 = await api.Marks.AddPartMark(markId).Value();

            // Assert
            Assert.Equal(0, partMark1.Index);
            Assert.Equal(1, partMark2.Index);
            Assert.Equal(2, partMark3.Index);
        }

        [Fact]
        public async Task DeleteLastPartMark_AfterAdded_NoContent()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            await api.Marks.AddPartMark(markId);

            // Act
            var response = await api.Marks.DeleteLastPartMark(markId);

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async Task AddPartsToMark_AfterDeletedTenth_OkAndIndexEqualToExpected()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            for (int i = 0; i < 10; i++)
                await api.Marks.AddPartMark(markId);

            await api.Marks.DeleteLastPartMark(markId);

            // Act
            var response = await api.Marks.AddPartMark(markId);

            // Assert
            ResponseAssert.Ok(response);

            var partMark = response.Value;

            Assert.Equal(9, partMark.Index);
        }

        [Fact]
        public async Task AddPartToMark_MarkHasTemplateTask_TemplateTaskCopiedToPartMark()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            var templateTask = await api.TemplateTasks.CreateTemplateTask(markId).Value();

            Guid partMarkId = await api.Marks.AddPartMark(markId).Id();

            // Act
            var copiedTemplateTasks = await api.Marks.GetAllTemplateTasks(partMarkId);

            // Assert
            Assert.NotEqual(templateTask.Id, copiedTemplateTasks.First().Id);
            Assert.Equal(partMarkId, copiedTemplateTasks.First().MarkId);
            Assert.Equal(templateTask.Name, copiedTemplateTasks.First().Name);
            Assert.Equal(templateTask.ManHours, copiedTemplateTasks.First().ManHours);
            Assert.Equal(templateTask.CompletionPercentage, copiedTemplateTasks.First().CompletionPercentage);
        }

        //todo: проверять более подробно для нескольких шаблонных задач
        [Fact]
        public async Task AddPartToMark_MarkHasTemplateTaskOrder_TemplateTaskOrderCopiedToPartMark()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();
            Guid templateTaskId = await api.TemplateTasks.CreateTemplateTask(markId).Id();

            Guid[] templateTaskOrder = new Guid[] { templateTaskId };
            await api.Marks.SetOrderByMark(markId, templateTaskOrder);

            Guid partMarkId = await api.Marks.AddPartMark(markId).Id();

            // Act
            var copiedOrder = await api.Marks.GetOrderByMark(partMarkId);

            // Assert
            Assert.True(copiedOrder.Count() > 0);
        }

        [Fact]
        public async Task AddPartToMark_MarkHasCheckList_CheckListCopiedToPartMark()
        {
            // Arrange
            Guid folderId = await api.Folders.CreateFolder().Id();
            Guid markId = await api.Marks.CreateMark(folderId).Id();

            var checkList = ModelFactory.Create<CheckListModel>();
            await api.Marks.SetCheckList(markId, checkList);

            Guid partMarkId = await api.Marks.AddPartMark(markId).Id();

            // Act
            var copiedCheckList = await api.Marks.GetCheckList(partMarkId);

            // Assert
            Assert.True(checkList.Equals(copiedCheckList));
        }
    }
}
