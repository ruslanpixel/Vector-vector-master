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
    public class SetEnabledToMarkParametersTests : BaseSharedTests
    {
        private FolderModel folder;
        private MarkModel mark;
        private MarkParameterModel markParameter;

        public SetEnabledToMarkParametersTests(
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

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ExistsMarkParameter_False_Successfully(bool isEnabled)
        {
            // Arrange

            // Act
            var response = await api.MarkParameters.SetEnabled(mark, markParameter, isEnabled);

            // Assert
            response.NoContent();
        }

        [Fact]
        public async Task NonexistentMarkParameter_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentMarkParameterId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.MarkParameters.SetEnabled(nonexistentMarkParameterId,
                new SetEnabledModel
                {
                    MarkId = mark.Id,
                    IsEnabled = false
                });

            // Assert
            response.EntityNotFound<MarkParameter>(nonexistentMarkParameterId);
        }

        [Fact]
        public async Task NonexistentMark_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentMarkParameterId = Guid.NewGuid();
            var nonexistentMarkId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.MarkParameters.SetEnabled(nonexistentMarkParameterId,
                new SetEnabledModel
                {
                    MarkId = nonexistentMarkId,
                    IsEnabled = false
                });

            // Assert
            response.EntityNotFound<Mark>(nonexistentMarkId);
        }
    }
}
