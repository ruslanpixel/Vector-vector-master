using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Projects
{
    public class ProjectImagesTests : BaseTests, IClassFixture<ImagesFixture>
    {
        public TestFileData ImageFile { get; }

        public ProjectImagesTests(ImagesFixture fixture, ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
            ImageFile = fixture.Image;
        }

        [Fact]
        public async Task GetImage_ProjectNotExists_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentProjectId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Projects.GetImage(nonexistentProjectId);

            // Assert
            response.EntityNotFound<Project>(nonexistentProjectId);
        }

        [Fact]
        public async Task GetImage_ProjectNotHasImage_NotFoundWithExpectedMessage()
        {
            // Arrange
            var counterparty = await api.Projects.CreateProject(counterpartyId).Value();

            // Act
            ActStarted();
            var response = await api.Projects.GetImage(counterparty);

            // Assert
            response.ImageNotFound<Project>(counterparty.Id);
        }

        [Fact]
        public async Task GetImage_ProjectHasImage_OkAndHashCodeOfImageEqualToExpected()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();

            await api.Projects.SetImage(project, ImageFile);

            // Act
            var response = await api.Projects.GetImage(project);

            // Assert
            response.IsSuccessfulCodeAndStreamEqualTo(ImageFile.GetStream());
        }

        [Fact]
        public async Task GetImage_ProjectHasDeletedImage_NotFoundWithExpectedMessage()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();

            await api.Projects.SetImage(project, ImageFile);
            await api.Projects.DeleteImage(project);

            // Act
            ActStarted();
            var response = await api.Projects.GetImage(project);

            // Assert
            response.ImageNotFound<Project>(project.Id);
        }

        [Fact]
        public async Task SetImage_ValidImage_SuccessfulCode()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();

            // Act
            var response = await api.Projects.SetImage(project, ImageFile);

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task DeleteImage_ProjectHasImage_SuccessfulCode()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetImage(project, ImageFile);

            // Act
            var response = await api.Projects.DeleteImage(project);

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task DeleteImage_ProjectNotHasImage_SuccessfulCode()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();

            // Act
            var response = await api.Projects.DeleteImage(project);

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task GetImage_CustomerHasImage_ReturnedImageByCustomer()
        {
            // Arrange
            var counterparty = await api.Counterparties.CreateCounterparty().Value();
            await api.Counterparties.SetImage(counterparty, ImageFile);

            var project = await api.Projects.CreateProject(counterparty.Id).Value();

            // Act
            var response = await api.Projects.GetImage(project);

            // Assert
            response.IsSuccessfulCodeAndStreamEqualTo(ImageFile.GetStream());
        }
    }
}
