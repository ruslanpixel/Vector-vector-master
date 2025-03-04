using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Validators;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.MarkParameters
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class UpdateMarkParameterTests : BaseTests
    {
        private FolderModel folder;
        private MarkModel mark;
        private MarkParameterModel markParameter;

        public UpdateMarkParameterTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();
            markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();
        }

        [Fact]
        public async Task NonexistentMarkParamterAndExistsMark_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentMarkParamterId = Guid.NewGuid();

            var toUpdate = new UpdateMarkParameterModel();
            toUpdate.MarkId = mark.Id;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(nonexistentMarkParamterId, toUpdate);

            // Assert
            response.EntityNotFound<MarkParameter>(nonexistentMarkParamterId);
        }

        [Fact]
        public async Task NonexistentMark_NotFoundWithExpectedMessage()
        {
            // Arrange
            var nonexistentMarkParamterId = Guid.NewGuid();
            var nonexistentMarkId = Guid.NewGuid();

            var toUpdate = new UpdateMarkParameterModel();
            toUpdate.MarkId = nonexistentMarkId;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(nonexistentMarkParamterId, toUpdate);

            // Assert
            response.EntityNotFound<Mark>(nonexistentMarkId);
        }

        [Fact]
        public async Task ExistsMarkParameter_Updated()
        {
            // Arrange
            var toUpdate = markParameter.ToUpdate();


            // Act
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.NoContent();
        }

        [Fact]
        public async Task DeletedMarkParameter_NotFoundWithExpectedMessage()
        {
            // Arrange
            await api.MarkParameters.DeleteMarkParameter(markParameter.Id);

            var toUpdate = markParameter.ToUpdate();


            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.EntityNotFound<MarkParameter>(markParameter.Id);
        }

        [Fact]
        public async Task DeletedMark_NotFoundWithExpectedMessage()
        {
            // Arrange
            await api.Marks.DeleteMark(mark.Id);

            var toUpdate = markParameter.ToUpdate();

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.EntityNotFound<Mark>(mark.Id);
        }

        [Fact]
        public async Task ForPartMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();


            var toUpdate = markParameter.ToUpdate();
            toUpdate.MarkId = partMark.Id;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(partMark.Id, toUpdate);

            // Assert
            response.BadRequest("Cannot perform this action with PartMark");
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesIsNull_BadRequestWithExpectedMessage()
        {
            // Arrange
            var toUpdate = markParameter.ToUpdate();

            toUpdate.Type = MarkParameterType.Dictionary;
            toUpdate.AvailableValues = null;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.BadRequest(MarkParameterValidator.InvalidDictionaryContent);
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesIsEmpty_BadRequestWithExpectedMessage()
        {
            // Arrange
            var toUpdate = markParameter.ToUpdate();

            toUpdate.Type = MarkParameterType.Dictionary;
            toUpdate.AvailableValues = new KeyValuePair<string, int>[0];

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.BadRequest(MarkParameterValidator.EmptyDictionaryContent);
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesHasNonuniqueKeys_BadRequestWithExpectedMessage()
        {
            // Arrange
            var toUpdate = markParameter.ToUpdate();

            toUpdate.Type = MarkParameterType.Dictionary;
            toUpdate.AvailableValues = new KeyValuePair<string, int>[]
            {
                new KeyValuePair<string, int>("a", 15),
                new KeyValuePair<string, int>("a", 30)
            };

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.BadRequest(MarkParameterAvailableValuesDictionary.UniqueKeys);
        }

        [Fact]
        public async Task TypeIsDictionary_AvailableValuesHasNonuniqueValues_BadRequestWithExpectedMessage()
        {
            // Arrange
            var toUpdate = markParameter.ToUpdate();

            toUpdate.Type = MarkParameterType.Dictionary;
            toUpdate.AvailableValues = new KeyValuePair<string, int>[]
            {
                new KeyValuePair<string, int>("a", 15),
                new KeyValuePair<string, int>("b", 15)
            };

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.BadRequest(MarkParameterAvailableValuesDictionary.UniqueValues);
        }


        [Fact]
        public async Task TypeIsNumber_AvailableValuesIsNotNull_BadRequestWithExpectedMessage()
        {
            // Arrange
            var toUpdate = markParameter.ToUpdate();

            toUpdate.Type = MarkParameterType.Number;
            toUpdate.AvailableValues = new KeyValuePair<string, int>[]
            {
                new KeyValuePair<string, int>("a", 15)
            };

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.BadRequest(MarkParameterValidator.InvalidNumberContent);
        }

        [Fact]
        public async Task VaribaleNameExistsOnMark_InDifferentCase_BadRequestWithExpectedMessage()
        {
            // Arrange
            var variableName = "anyName";

            var newMarkParameter = await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName.ToLower());

            var toUpdate = markParameter.ToUpdate();
            toUpdate.VariableName = variableName.ToUpper();

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.BadRequest(MarkValidator.MarkParameterVariableNameAlreadyExits);
        }

        [Fact]
        public async Task DeletedVaribaleNameExistsOnMark_Updated()
        {
            // Arrange
            var variableName = "anyName";

            var newMarkParameter = await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName).Value();
            await api.MarkParameters.DeleteMarkParameter(newMarkParameter.Id);

            var toUpdate = markParameter.ToUpdate();
            toUpdate.VariableName = variableName;

            // Act
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.NoContent();
        }

        [Fact]
        public async Task NameExistsOnOtherMark_Update()
        {
            // Arrange
            var otherMark = await api.Marks.CreateMark(folder).Value();

            var name = "anyName";
            await api.MarkParameters.CreateMarkParameter(otherMark, name: name);

            var toUpdate = markParameter.ToUpdate();
            toUpdate.Name = name;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.NoContent();
        }

        [Fact]
        public async Task VaribaleNameExistsOnOtherMark_Created()
        {
            // Arrange
            var otherMark = await api.Marks.CreateMark(folder).Value();

            var variableName = "anyName";

            await api.MarkParameters.CreateMarkParameter(otherMark, variableName: variableName);

            var toUpdate = markParameter.ToUpdate();
            toUpdate.VariableName = variableName;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.NoContent();
        }

        [Fact]
        public async Task NameExistsOnMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            var name = "anyName";
            await api.MarkParameters.CreateMarkParameter(mark, name: name);

            var toUpdate = markParameter.ToUpdate();
            toUpdate.Name = name;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            var xxx = await api.Marks.GetMarkParameters(mark.Id).Value();

            // Assert
            response.BadRequest(MarkValidator.MarkParameterNameAlreadyExits);
        }

        [Fact]
        public async Task DeletedNameExistsOnMark_NoContent()
        {
            // Arrange
            var name = "anyName";
            var newMarkParameter = await api.MarkParameters.CreateMarkParameter(mark, name: name).Value();
            await api.MarkParameters.DeleteMarkParameter(newMarkParameter.Id);

            var toUpdate = markParameter.ToUpdate();
            toUpdate.Name = name;

            // Act
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.NoContent();
        }

        [Fact]
        public async Task VaribaleNameExistsOnMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            var variableName = "anyName";

            await api.MarkParameters.CreateMarkParameter(mark, variableName: variableName);

            var toUpdate = markParameter.ToUpdate();
            toUpdate.VariableName = variableName;

            // Act
            ActStarted();
            var response = await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate);

            // Assert
            response.BadRequest(MarkValidator.MarkParameterVariableNameAlreadyExits);
        }

        [Fact]
        public async Task ModelNotChangedResetValuesIsTrue_ValueResetOnStageMark()
        {
            // Arrange
            var resetValues = true;
            var anyValue = 5;
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue)
                }).Value();

            var toUpdate = markParameter.ToUpdate();

            // Act
            await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate, resetValues);

            // Assert
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();
            var parameterValue = parameterValues.Values.First(pv => pv.MarkParameterId == markParameter.Id);

            Assert.Null(parameterValue.Value);
        }

        [Fact]
        public async Task ModelNotChangedResetValuesIsFalse_ValueDoesNotResetOnStageMark()
        {
            // Arrange
            var resetValues = false;
            var anyValue = 5;
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue)
                }).Value();

            var toUpdate = markParameter.ToUpdate();

            // Act
            await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate, resetValues);

            // Assert
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();
            var parameterValue = parameterValues.Values.First(pv => pv.MarkParameterId == markParameter.Id);

            Assert.Equal(anyValue, parameterValue.Value);
        }

        [Fact]
        public async Task TypeChangedResetValuesIsFalse_ValueResetOnStageMark()
        {
            // Arrange
            var resetValues = false;
            var anyValue = 5;
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();
            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue)
                }).Value();

            var toUpdate = markParameter.ToUpdate();

            toUpdate.Type = MarkParameterType.Dictionary;
            toUpdate.AvailableValues = new KeyValuePair<string, int>[]
               {
                new KeyValuePair<string, int>("a", 15),
                new KeyValuePair<string, int>("b", 30)
               };

            // Act
            await api.MarkParameters.UpdateMarkParameter(markParameter.Id, toUpdate, resetValues);

            // Assert
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();
            var parameterValue = parameterValues.Values.First(pv => pv.MarkParameterId == markParameter.Id);

            Assert.Null(parameterValue.Value);
        }
    }
}
