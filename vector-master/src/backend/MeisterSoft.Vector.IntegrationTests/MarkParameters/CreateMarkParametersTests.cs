using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Validators;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.MarkParameters
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class CreateMarkParametersTests : BaseSharedTests
    {
        private FolderModel folder;
        private MarkModel mark;

        public CreateMarkParametersTests(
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
        public async Task NormalModel_CretedWithResult()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            // Act
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.Created();

            var actualMarkParameter = response.Value;

            Assert.NotEqual(Guid.Empty, actualMarkParameter.Id);
            Assert.True(actualMarkParameter.IsEnabled);
            Assert.Equal(mark.Id, actualMarkParameter.MarkId);
            Assert.Equal(createMarkParameterModel.Name, actualMarkParameter.Name);
            Assert.Equal(createMarkParameterModel.Description, actualMarkParameter.Description);
            Assert.Equal(createMarkParameterModel.VariableName, actualMarkParameter.VariableName);
            Assert.Equal(createMarkParameterModel.Unit, actualMarkParameter.Unit);
        }

        [Fact]
        public async Task TypeIsNumber_Created()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            createMarkParameterModel.Type = MarkParameterType.Number;
            createMarkParameterModel.AvailableValues = null;

            // Act
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.Created();
        }

        [Fact]
        public async Task TypeIsDictionary_Created()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            createMarkParameterModel.Type = MarkParameterType.Dictionary;
            createMarkParameterModel.AvailableValues = new KeyValuePair<string, int>[]
                {
                    new KeyValuePair<string, int>("any", 100)
                };

            // Act
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.Created();
        }

        [Fact]
        public async Task NameExistsOnOtherMark_Created()
        {
            // Arrange
            var otherMark = await api.Marks.CreateMark(folder).Value();

            var name = "anyName";
            await api.MarkParameters.CreateMarkParameter(otherMark, name: name);

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(mark, name: name);

            // Assert
            response.Created();
        }

        [Fact]
        public async Task VaribaleNameExistsOnOtherMark_Created()
        {
            // Arrange
            var otherMark = await api.Marks.CreateMark(folder).Value();

            var variableName = "anyName";

            await api.MarkParameters.CreateMarkParameter(otherMark, variableName: variableName);

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName);

            // Assert
            response.Created();
        }

        [Fact]
        public async Task NameExistsOnMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            var name = "anyName";
            await api.MarkParameters.CreateMarkParameter(mark, name: name);

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(mark, name: name);

            // Assert
            response.BadRequest(MarkValidator.MarkParameterNameAlreadyExits);
        }

        [Fact]
        public async Task DeletedNameExistsOnMark_Created()
        {
            // Arrange
            var name = "anyName";
            var markParameter = await api.MarkParameters.CreateMarkParameter(mark, name: name).Value();
            await api.MarkParameters.DeleteMarkParameter(markParameter.Id);

            // Act
            var response = await api.MarkParameters.CreateMarkParameter(mark, name: name);

            // Assert
            response.Created();
        }

        [Fact]
        public async Task VaribaleNameExistsOnMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            var variableName = "anyName";

            await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName);

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName);

            // Assert
            response.BadRequest(MarkValidator.MarkParameterVariableNameAlreadyExits);
        }

        [Fact]
        public async Task DeletedVaribaleNameExistsOnMark_Created()
        {
            // Arrange
            var variableName = "anyName";

            var markParameter = await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName).Value();
            await api.MarkParameters.DeleteMarkParameter(markParameter.Id);

            // Act
            var response = await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName);

            // Assert
            response.Created();
        }

        [Fact]
        public async Task VaribaleNameExistsOnMark_InDifferentCase_BadRequestWithExpectedMessage()
        {
            // Arrange
            var variableName = "anyName";

            await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName.ToLower());

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName.ToUpper());

            // Assert
            response.BadRequest(MarkValidator.MarkParameterVariableNameAlreadyExits);
        }

        [Fact]
        public async Task NonexistentMarkId_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentMarkId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(nonexistentMarkId);

            // Assert
            response.EntityNotFound<Mark>(nonexistentMarkId);
        }

        [Fact]
        public async Task DeletedMark_NotFoundWithExpectedMessage()
        {
            // Arrange
            await api.Marks.DeleteMark(mark.Id);

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(mark);

            // Assert
            response.EntityNotFound<Mark>(mark.Id);
        }

        [Fact]
        public async Task TypeIsNumber_AvailableValuesIsNotNull_BadRequestWithExpectedMessage()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            createMarkParameterModel.Type = MarkParameterType.Number;
            createMarkParameterModel.AvailableValues = new KeyValuePair<string, int>[]
            {
                new KeyValuePair<string, int>("a", 15)
            };

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.BadRequest(MarkParameterValidator.InvalidNumberContent);
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesIsNull_BadRequestWithExpectedMessage()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            createMarkParameterModel.Type = MarkParameterType.Dictionary;
            createMarkParameterModel.AvailableValues = null;

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.BadRequest(MarkParameterValidator.InvalidDictionaryContent);
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesIsEmpty_BadRequestWithExpectedMessage()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            createMarkParameterModel.Type = MarkParameterType.Dictionary;
            createMarkParameterModel.AvailableValues = new KeyValuePair<string, int>[0];

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.BadRequest(MarkParameterValidator.EmptyDictionaryContent);
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesHasNonuniqueKeys_BadRequestWithExpectedMessage()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            createMarkParameterModel.Type = MarkParameterType.Dictionary;
            createMarkParameterModel.AvailableValues = new KeyValuePair<string, int>[]
            {
                new KeyValuePair<string, int>("a", 15),
                new KeyValuePair<string, int>("a", 30)
            };

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.BadRequest(MarkParameterAvailableValuesDictionary.UniqueKeys);
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesHasNonuniqueValues_BadRequestWithExpectedMessage()
        {
            // Arrange
            var createMarkParameterModel = ModelFactory.Create<CreateMarkParameterModel>();
            createMarkParameterModel.MarkId = mark.Id;

            createMarkParameterModel.Type = MarkParameterType.Dictionary;
            createMarkParameterModel.AvailableValues = new KeyValuePair<string, int>[]
            {
                new KeyValuePair<string, int>("a", 15),
                new KeyValuePair<string, int>("b", 15)
            };

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(createMarkParameterModel);

            // Assert
            response.BadRequest(MarkParameterAvailableValuesDictionary.UniqueValues);
        }

        [Fact]
        public async Task ForPartMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();

            // Act
            ActStarted();
            var response = await api.MarkParameters.CreateMarkParameter(partMark.Id);

            // Assert
            response.BadRequest("Cannot perform this action with PartMark");
        }
    }
}
