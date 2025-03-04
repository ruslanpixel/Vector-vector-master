using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.MarkParameters
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class GetMarkParametersByMarkTests : BaseSharedTests
    {
        private FolderModel folder;
        private MarkModel mark;

        public GetMarkParametersByMarkTests(
            ITestOutputHelper testOutputHelper,
            SharedTestsFixture classFixture) : base(testOutputHelper, classFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();
        }

        [Fact]
        public async Task ExistsMarkWithOutParameters_OkAndEmptyList()
        {
            // Arrange

            // Act
            var response = await api.Marks.GetMarkParameters(mark.Id);

            // Assert
            response.Ok();

            Assert.Empty(response.Value);
        }

        [Fact]
        public async Task ExistsMarkWithParameter_ParameterPropertiesEqualsToExpected()
        {
            // Arrange
            var markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();

            // Act
            var response = await api.Marks.GetMarkParameters(mark.Id);

            // Assert
            response.Ok();

            var actualMarkParameter = response.Value.First();

            Assert.Equal(markParameter.Id, actualMarkParameter.Id);
            Assert.Equal(mark.Id, actualMarkParameter.MarkId);
            Assert.Equal(markParameter.Name, actualMarkParameter.Name);
            Assert.Equal(markParameter.Description, actualMarkParameter.Description);
            Assert.Equal(markParameter.VariableName, actualMarkParameter.VariableName);
            Assert.Equal(markParameter.Unit, actualMarkParameter.Unit);
        }

        [Fact]
        public async Task MarkHasParameter_ParameterReturned()
        {
            // Arrange
            var markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();

            // Act
            var parameters = await api.Marks.GetMarkParameters(mark.Id).Value();

            // Assert
            Assert.Contains(markParameter.Id, parameters.Select(mp => mp.Id));
        }

        [Fact]
        public async Task ByPartMark_ParentMarkHasParameter_ParameterReturnedFromParent()
        {
            // Arrange
            var markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();
            var partMark = await api.Marks.AddPartMark(mark).Value();

            // Act
            var parameters = await api.Marks.GetMarkParameters(partMark.Id).Value();

            // Assert
            Assert.Contains(markParameter.Id, parameters.Select(mp => mp.Id));
        }

        [Fact]
        public async Task ExistsPartMark_Ok()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();

            // Act
            var response = await api.Marks.GetMarkParameters(partMark.Id);

            // Assert
            response.Ok();
        }

        [Fact]
        public async Task NonexistsMark_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentMarkParamterId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.Marks.GetMarkParameters(nonexistentMarkParamterId);

            // Assert
            response.EntityNotFound<Mark>(nonexistentMarkParamterId);
        }

        [Fact]
        public async Task DeletedMark_NotFoundWithExpectedMessage()
        {
            // Arrange
            await api.Marks.DeleteMark(mark.Id);

            // Act
            ActStarted();
            var response = await api.Marks.GetMarkParameters(mark.Id);

            // Assert
            response.EntityNotFound<Mark>(mark.Id);
        }

        [Fact]
        public async Task MarkHasDeletedParameter_DeletedParameterDoesNotContain()
        {
            // Arrange
            var markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();
            await api.MarkParameters.DeleteMarkParameter(markParameter.Id);

            // Act
            var parameters = await api.Marks.GetMarkParameters(mark.Id).Value();

            // Assert
            Assert.DoesNotContain(markParameter.Id, parameters.Select(mp => mp.Id));
        }
    }
}
