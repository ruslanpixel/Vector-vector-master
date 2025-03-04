using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.CreateTemplateTasksFromFile
{
    public class CreateTemplateTasksFromFileNegativeTests : CreateTemplateTasksFromFileBaseTests
    {
        public TestFileData EmptySinglelineRowFile { get; }
        public TestFileData EmptyMultilineRowFile { get; }
        public TestFileData EmptySinglelineTitleFile { get; }
        public TestFileData EmptyMultilineTitleFile { get; }
        public TestFileData EmptyNumberFile { get; }
        public TestFileData InvalidNumberFile { get; }
        public TestFileData EmptyManHoursFile { get; }
        public TestFileData InvalidManHoursFile { get; }
        public TestFileData EmptyCompletionPercentageFile { get; }
        public TestFileData InvalidCompletionPercentageFile { get; }
        public TestFileData InvalidNumberOrderStartFromNotOneFile { get; }
        public TestFileData InvalidNumberOrderNumberSkippedFile { get; }
        public TestFileData InvalidNumberOrderNumbersSwappedFile { get; }
        public TestFileData EmptyHeaderFile { get; }

        public CreateTemplateTasksFromFileNegativeTests(TemplateTasksFilesFixture fixture,
            ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            EmptySinglelineRowFile = fixture.InvalidEmptySinglelineRow;
            EmptyMultilineRowFile = fixture.InvalidEmptyMultilineRow;
            EmptySinglelineTitleFile = fixture.InvalidEmptySinglelineTitle;
            EmptyMultilineTitleFile = fixture.InvalidEmptyMultilineTitle;
            EmptyNumberFile = fixture.InvalidEmptyNumber;
            InvalidNumberFile = fixture.InvalidInvalidNumber;
            EmptyManHoursFile = fixture.InvalidEmptyManHours;
            InvalidManHoursFile = fixture.InvalidInvalidManHours;
            EmptyCompletionPercentageFile = fixture.InvalidEmptyCompletionPercentage;
            InvalidCompletionPercentageFile = fixture.InvalidInvalidCompletionPercentage;
            InvalidNumberOrderStartFromNotOneFile = fixture.InvalidInvalidNumberOrderStartFromNotOne;
            InvalidNumberOrderNumberSkippedFile = fixture.InvalidInvalidNumberOrderNumberSkipped;
            InvalidNumberOrderNumbersSwappedFile = fixture.InvalidInvalidNumberOrderNumbersSwapped;
            EmptyHeaderFile = fixture.EmptyHeader;
        }

        [Fact(Skip = "NotWork")]
        public async void EmptySinglelineRow_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptySinglelineRowFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact(Skip = "NotWork")]
        public async void EmptyMultilineRow_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyMultilineRowFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void EmptySinglelineTitle_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptySinglelineTitleFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void EmptyMultilineTitle_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyMultilineTitleFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void EmptyNumber_BadReuest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyNumberFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void InvalidNumber_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, InvalidNumberFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void EmptyManHours_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyManHoursFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void InvalidManHours_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, InvalidManHoursFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void EmptyCompletionPercentage_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyCompletionPercentageFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void InvalidCompletionPercentage_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, InvalidCompletionPercentageFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }


        //todo : ренейм их
        [Fact]
        public async void NumberOrderStartFromNotOne_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, InvalidNumberOrderStartFromNotOneFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void NumberOrderNumberSkipped_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, InvalidNumberOrderNumberSkippedFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void NumberOrderNumbersSwapped_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, InvalidNumberOrderNumbersSwappedFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void EmptyHeader_BadRequest()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.CreateTemplateTasksFromFile(markId, EmptyHeaderFile);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        //todo: добавить тесты на смещение таблицы
    }
}
