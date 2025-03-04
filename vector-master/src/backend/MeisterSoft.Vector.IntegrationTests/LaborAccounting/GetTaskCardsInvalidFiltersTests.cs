using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Application.LaborAccounting.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.LaborAccounting
{
    public class GetTaskCardsInvalidFiltersTests : BaseTests
    {
        public GetTaskCardsInvalidFiltersTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task ProjectIdNotNullAndEmpty_BadRequestWithExpectedMessage()
        {
            // Arrange

            var projectIds = new Guid[0];

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(projectIds: projectIds);

            // Assert
            response.BadRequest(string.Format(FilterValuesValidator.notEmptyPattern,
                nameof(GetTaskCardsFiltersModel.ProjectIds)));
        }

        [Fact]
        public async Task ProjectIdNonexistent_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentId = Guid.NewGuid();

            var projectIds = new Guid[] { nonexistentId };

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(projectIds: projectIds);

            // Assert
            response.NotFound(string.Format(FilterValuesValidator.nonexistentPattern,
                nameof(GetTaskCardsFiltersModel.ProjectIds)));
        }

        [Fact]
        public async Task StageMarkIdNotNullAndEmpty_BadRequestWithExpectedMessage()
        {
            // Arrange

            var stageMarkIds = new Guid[0];

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(stageMarkIds: stageMarkIds);

            // Assert
            response.BadRequest(string.Format(FilterValuesValidator.notEmptyPattern,
                nameof(GetTaskCardsFiltersModel.MarkIds)));
        }

        [Fact]
        public async Task StageMarkIdNonexistent_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentId = Guid.NewGuid();

            var stageMarkIds = new Guid[] { nonexistentId };

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(stageMarkIds: stageMarkIds);

            // Assert
            response.NotFound(string.Format(FilterValuesValidator.nonexistentPattern,
                nameof(GetTaskCardsFiltersModel.MarkIds)));
        }

        [Fact]
        public async Task AuthorIdNotNullAndEmpty_BadRequestWithExpectedMessage()
        {
            // Arrange

            var authorIds = new Guid[0];

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(authorIds: authorIds);

            // Assert
            response.BadRequest(string.Format(FilterValuesValidator.notEmptyPattern,
                nameof(GetTaskCardsFiltersModel.AuthorIds)));
        }

        [Fact(Skip = "NotImplemented")]
        public async Task AuthorIdNonexistent_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentId = Guid.NewGuid();

            var authorIds = new Guid[] { nonexistentId };

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(authorIds: authorIds);

            // Assert
            response.NotFound(string.Format(FilterValuesValidator.nonexistentPattern,
                nameof(GetTaskCardsFiltersModel.AuthorIds)));
        }

        [Fact]
        public async Task FromBetterThenTo_BadRequestWithExpectedMessage()
        {
            // Arrange

            var from = ModelFactory.DefaultEndDate;
            var to = ModelFactory.DefaultStartDate;

            // Act
            ActStarted();
            var response = await api.LaborAccounting.GetTaskCards(duration: new DateRangeModel(from, to));

            // Assert
            response.BadRequest($"{nameof(from)} more than {nameof(to)}");
        }

    }
}
