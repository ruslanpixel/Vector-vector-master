using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.CreateTemplateTasksFromFile
{
    public sealed class CreateTemplateTasksFromFileTests : CreateTemplateTasksFromFileBaseTests
    {
        private TestFileData NormalFile { get; }
        private TestFileData EmptyFile { get; }
        private TestFileData NormalForTestOrderingFile { get; }
        private TestFileData StrangeFile { get; set; }


        public CreateTemplateTasksFromFileTests(TemplateTasksFilesFixture fixture,
            ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            NormalFile = fixture.Normal;
            EmptyFile = fixture.NormalEmpty;
            NormalForTestOrderingFile = fixture.NormalForTestOrdering;
            StrangeFile = fixture.NormalStrange;
        }

        [Fact]
        public async void NormalFile_OkAndTempalateTasksCountMeetsExpectations()
        {
            // Arrange
            const int expectedCreatedTemplateTasksFromFileCount = 33;

            // Act
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, NormalFile);

            // Assert
            ResponseAssert.Ok(response);
            Assert.Equal(expectedCreatedTemplateTasksFromFileCount, response.Value.Count());
        }

        [Fact]
        public async void NormalFileAndMarkHasTemplateTask_OldTempalateTaskDeleted()
        {
            Guid oldTempalteTaskId = await api.TemplateTasks.CreateTemplateTask(markId).Id();

            // Act
            await api.Marks.CreateTemplateTasksFromFile(markId, NormalFile);

            // Assert
            var cratedTemplateTasks = await api.Marks.GetAllTemplateTasks(markId);

            Assert.DoesNotContain(oldTempalteTaskId, cratedTemplateTasks.Select(tt => tt.Id));
        }

        [Fact]
        public async void NormalFile_OrderChangedAndContainsAllIds()
        {
            // Arrange
            const int expectedOrderCount = 33;

            // Act
            await api.Marks.CreateTemplateTasksFromFile(markId, NormalFile);

            // Assert
            Guid[] order = await api.Marks.GetOrderByMark(markId);

            Assert.NotNull(order);
            Assert.Equal(expectedOrderCount, order.Count());
            Assert.True(order.All(o => o != Guid.Empty));
            Assert.Equal(order.Count(), order.Distinct().Count());
        }

        [Fact]
        public async void NormalFile_OrderContainsAllIdsOfCreatedTemplateTasks()
        {
            // Arrange

            // Act
            await api.Marks.CreateTemplateTasksFromFile(markId, NormalFile);

            // Assert
            Guid[] order = await api.Marks.GetOrderByMark(markId);
            var cratedTemplateTasks = await api.Marks.GetAllTemplateTasks(markId);
            var cratedTemplateTasksIds = cratedTemplateTasks.Select(tt => tt.Id).ToArray();

            Assert.Equal(order.OrderBy(o => o), cratedTemplateTasksIds.OrderBy(o => o));
        }

        [Fact]
        public async void NormalFile_OrderExpectedOrdered()
        {
            // Arrange

            // Act
            TemplateTaskModel[] cratedTemplateTasks = await api.Marks.CreateTemplateTasksFromFile(markId,
                NormalForTestOrderingFile).Value();

            // Assert
            Guid[] order = await api.Marks.GetOrderByMark(markId);

            var cratedTemplateTasksIds = cratedTemplateTasks.Select(tt => tt.Id).ToArray();

            string[] expectedNames = new string[] { "a", "b", "c" };

            Assert.Equal(order[0], cratedTemplateTasks.First(tt => tt.Name == expectedNames[0]).Id);
            Assert.Equal(order[1], cratedTemplateTasks.First(tt => tt.Name == expectedNames[1]).Id);
            Assert.Equal(order[2], cratedTemplateTasks.First(tt => tt.Name == expectedNames[2]).Id);
        }

        [Fact]
        public async void NormalFile_AllColumnsOfMultilineRowNormalParsedAndContainsExpectedLineBreakSeparator()
        {
            // Arrange
            const int multilineRowNumber = 6;

            string[] expectedStrings = new string[]
            {
                "Выбрать формат для каждого чертежа из условия степени его заполнения не менее 70 %.",
                "Формат выбрать по ГОСТ 2.301-68"
            };

            const string expectedLineBreakSeparator = "\r\n";

            const decimal expectedCompletionPercentage = 2;
            const decimal expectedManHours = 1;

            var fileWithMultilineTitle = NormalFile;

            // Act
            await api.Marks.CreateTemplateTasksFromFile(markId, fileWithMultilineTitle);

            // Assert
            Guid[] order = await api.Marks.GetOrderByMark(markId);

            Guid multilineRowNumberId = order[multilineRowNumber - 1];

            var cratedTemplateTasks = await api.Marks.GetAllTemplateTasks(markId);

            var templateTask = cratedTemplateTasks.FirstOrDefault(tt => tt.Id == multilineRowNumberId);

            Assert.NotNull(templateTask);
            Assert.Contains(expectedStrings[0], templateTask.Name);
            Assert.Contains(expectedStrings[1], templateTask.Name);
            Assert.Contains(expectedLineBreakSeparator, templateTask.Name);
            Assert.Equal(expectedCompletionPercentage, templateTask.CompletionPercentage);
            Assert.Equal(expectedManHours, templateTask.ManHours);
        }

        [Fact]
        public async void EmptyFileAndMarkHasTemplateTask_NewTemplateTasksNotCreatedAllOldTemplateTasksDeleted()
        {
            Guid oldTempalteTaskId = await api.TemplateTasks.CreateTemplateTask(markId).Id();

            // Act
            var createdTemplateTasks = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyFile).Value();

            // Assert
            var templateTasks = await api.Marks.GetAllTemplateTasks(markId);

            Assert.Empty(createdTemplateTasks);
            Assert.Empty(templateTasks);
        }

        [Fact]
        public async void EmptyFileAndMarkHasTemplateTask_OrderEmpty()
        {
            Guid oldTempalteTaskId = await api.TemplateTasks.CreateTemplateTask(markId).Id();

            // Act
            var createdTemplateTasks = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyFile).Value();

            // Assert
            Guid[] order = await api.Marks.GetOrderByMark(markId);

            Assert.Empty(order);
        }

        [Fact]
        public async void EmptyFileAndMarkNotHasTemplateTask_OrderEmpty()
        {
            Guid oldTempalteTaskId = await api.TemplateTasks.CreateTemplateTask(markId).Id();

            // Act
            var createdTemplateTasks = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyFile).Value();

            // Assert
            Guid[] order = await api.Marks.GetOrderByMark(markId);

            Assert.Empty(order);
        }

        // Тест для бага VEC-1967 "Не могу загрузить список задач в справочнике на марку"
        [Fact]
        public async void StrangeFile_UploadedWithoutErrors()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, StrangeFile);

            // Assert
            ResponseAssert.BadRequest(response);
            Assert.Contains("Empty", response.Content);
            Assert.Contains("CompletionPercentage", response.Content);
        }
    }
}
