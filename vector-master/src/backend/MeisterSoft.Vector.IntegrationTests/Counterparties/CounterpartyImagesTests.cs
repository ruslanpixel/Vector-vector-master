using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Counterparties
{
    public class CounterpartyImagesTests : BaseTests, IClassFixture<ImagesFixture>
    {
        public TestFileData ImageFile { get; }

        public CounterpartyImagesTests(ImagesFixture fixture, ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            ImageFile = fixture.Image;
        }

        [Fact]
        public async Task GetImage_CounterpartyNotExists_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentCounterpartyId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Counterparties.GetImage(nonexistentCounterpartyId);

            // Assert
            response.EntityNotFound<Counterparty>(nonexistentCounterpartyId);
        }

        [Fact]
        public async Task GetImage_CounterpartyNotHasImage_NotFoundWithExpectedMessage()
        {
            // Arrange
            var counterparty = await api.Counterparties.CreateCounterparty().Value();

            // Act
            ActStarted();
            var response = await api.Counterparties.GetImage(counterparty);

            // Assert
            response.ImageNotFound<Counterparty>(counterparty.Id);
        }

        [Fact]
        public async Task GetImage_CounterpartyHasImage_OkAndHashCodeOfImageEqualToExpected()
        {
            // Arrange
            var counterparty = await api.Counterparties.CreateCounterparty().Value();

            await api.Counterparties.SetImage(counterparty, ImageFile);

            // Act
            var response = await api.Counterparties.GetImage(counterparty);

            // Assert
            response.IsSuccessfulCodeAndStreamEqualTo(ImageFile.GetStream());
        }

        [Fact]
        public async Task GetImage_CounterpartyHasDeletedImage_NotFoundWithExpectedMessage()
        {
            // Arrange
            var counterparty = await api.Counterparties.CreateCounterparty().Value();

            await api.Counterparties.SetImage(counterparty, ImageFile);
            await api.Counterparties.DeleteImage(counterparty);

            // Act
            ActStarted();
            var response = await api.Counterparties.GetImage(counterparty);

            // Assert
            response.ImageNotFound<Counterparty>(counterparty.Id);
        }

        [Fact]
        public async Task SetImage_ValidImage_SuccessfulCode()
        {
            // Arrange
            var counterparty = await api.Counterparties.CreateCounterparty().Value();

            // Act
            var response = await api.Counterparties.SetImage(counterparty, ImageFile);

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task DeleteImage_CounterpartyHasImage_SuccessfulCode()
        {
            // Arrange
            var counterparty = await api.Counterparties.CreateCounterparty().Value();
            await api.Counterparties.SetImage(counterparty, ImageFile);

            // Act
            var response = await api.Counterparties.DeleteImage(counterparty);

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task DeleteImage_CounterpartyNotHasImage_SuccessfulCode()
        {
            // Arrange
            var counterparty = await api.Counterparties.CreateCounterparty().Value();

            // Act
            var response = await api.Counterparties.DeleteImage(counterparty);

            // Assert
            response.IsSuccessfulCode();
        }
    }
}
