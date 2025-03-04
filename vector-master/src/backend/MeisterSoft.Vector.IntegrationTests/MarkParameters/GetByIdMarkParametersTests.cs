using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.MarkParameters
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class GetByIdMarkParametersTests : BaseSharedTests
    {
        private FolderModel folder;
        private MarkModel mark;
        private MarkParameterModel markParameter;

        public GetByIdMarkParametersTests(
            ITestOutputHelper testOutputHelper,
            SharedTestsFixture classFixture) : base(testOutputHelper, classFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();
            markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();
        }

        [Fact]
        public async Task ExistsMarkParameter_Deleted()
        {
            // Arrange

            // Act
            var response = await api.MarkParameters.GetMarkParameterById(markParameter.Id);

            // Assert
            response.Ok();

            var actualMarkParameter = response.Value;

            Assert.Equal(mark.Id, actualMarkParameter.MarkId);
            Assert.Equal(markParameter.Name, actualMarkParameter.Name);
            Assert.Equal(markParameter.Description, actualMarkParameter.Description);
            Assert.Equal(markParameter.VariableName, actualMarkParameter.VariableName);
            Assert.Equal(markParameter.Unit, actualMarkParameter.Unit);
        }

        [Fact]
        public async Task NonexistentMarkParameter_NotFound()
        {
            // Arrange
            var nonexistentMarkParamterId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.MarkParameters.GetMarkParameterById(nonexistentMarkParamterId);

            // Assert
            response.EntityNotFound<MarkParameter>(nonexistentMarkParamterId);
        }

        [Fact]
        public async Task AlreadyDeletedMarkParameter_NotFound()
        {
            // Arrange
            await api.MarkParameters.DeleteMarkParameter(markParameter.Id);

            // Act
            ActStarted();
            var response = await api.MarkParameters.GetMarkParameterById(markParameter.Id);

            // Assert
            response.EntityNotFound<MarkParameter>(markParameter.Id);
        }
    }
}
