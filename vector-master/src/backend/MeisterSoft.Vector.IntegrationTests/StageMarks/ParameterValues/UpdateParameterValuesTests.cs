using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Commands.StageMarks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
namespace MeisterSoft.Vector.IntegrationTests.StageMarks.ParameterValues
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class UpdateParameterValuesTests : BaseSharedTests
    {
        private readonly AvailableValuesContainer availableValuesContainer = new AvailableValuesContainer();

        private MarkParameterModel markParameter;
        private StageModel stage;
        private FolderModel folder;
        private MarkModel mark;

        public UpdateParameterValuesTests(
            ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();
            markParameter = await api.MarkParameters.CreateMarkParameter(mark,
                type: MarkParameterType.Dictionary, availableValues: availableValuesContainer.GetOrigin()).Value();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            stage = await api.Stages.CreateStage(project).Value();
        }

        [Fact]
        public async Task NotUniqueParameteters_BadRequestWithExpectedMessage()
        {
            // Arrange
            int? anyValue = 5;

            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue),
                }).Value();

            // Act
            ActStarted();
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue),
                    new ParameterValueModel(markParameter.Id, anyValue)
                });

            // Assert
            response.BadRequest(ParameterValuesValidator.MarkParameterIdsHasDublicates);
        }

        [Fact]
        public async Task NonexistentParameter_NotFoundWithExpectedMessage()
        {
            // Arrange
            Guid nonexistentParameterId = Guid.NewGuid();
            int? anyValue = 5;

            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue),
                }).Value();

            // Act
            ActStarted();
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(nonexistentParameterId, anyValue)
                });

            // Assert
            response.BadRequest(ParameterValuesValidator.OneOrMoreMarkParametersWereNotFound);
        }

        [Fact]
        public async Task ParameterFromAnotherMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            int? anyValue = 5;

            var anotherMark = await api.Marks.CreateMark(folder).Value();
            var fromAnotherMarkParameterId = await api.MarkParameters.CreateMarkParameter(anotherMark).Id();

            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue)
                }).Value();

            // Act
            ActStarted();
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(fromAnotherMarkParameterId, anyValue)
                });

            // Assert
            response.BadRequest(ParameterValuesValidator.OneOrMoreMarkParametersBelongToTheAnotherMark);
        }

        [Fact]
        public async Task NotAllParametersContains_ParameterIsEnabled_BadRequestWithExpectedMessage()
        {
            // Arrange
            int? anyValue = 5;

            var anotherMarkParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();

            await api.MarkParameters.SetEnabled(mark, anotherMarkParameter, true);

            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue),
                    new ParameterValueModel(anotherMarkParameter.Id, anyValue)
                }).Value();

            // Act
            ActStarted();
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue)
                });

            // Assert
            response.BadRequest(ParameterValuesValidator.NotAllMarkParametersOfMarkAreSet);
        }

        [Fact]
        public async Task NotAllParametersContains_ParameterIsDisabled_BadRequestWithExpectedMessage()
        {
            // Arrange
            int? anyValue = 5;

            var anotherMarkParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();

            await api.MarkParameters.SetEnabled(mark, anotherMarkParameter, true);

            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
               parameterValues: new[]
               {
                    new ParameterValueModel(markParameter.Id, anyValue),
                    new ParameterValueModel(anotherMarkParameter.Id, anyValue)
               }).Value();

            // Act
            ActStarted();
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, anyValue)
                });

            // Assert
            response.BadRequest(ParameterValuesValidator.NotAllMarkParametersOfMarkAreSet);
        }

        [Fact]
        public async Task ParameterIsEnabled_ValueIsNull_BadRequestWithExpectedMessage()
        {
            // Arrange
            int? value = null;
            int? anyValue = 5;

            await api.MarkParameters.SetEnabled(mark, markParameter, true);

            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
               parameterValues: new[]
               {
                    new ParameterValueModel(markParameter.Id, anyValue)
               }).Value();

            // Act
            ActStarted();
            var response = await api.StageMarks.SetParameterValues(stageMark,
              parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, value)
                });

            // Assert
            response.BadRequest(StageMarksServiceValidator.InvalidParameterValues);
        }


        [Fact]
        public async Task ParameterIsDisabled_ValueIsNull_Success()
        {
            // Arrange
            int? value = null;

            await api.MarkParameters.SetEnabled(mark, markParameter, false);

            var stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
               parameterValues: new[]
               {
                    new ParameterValueModel(markParameter.Id, value)
               }).Value();

            // Act
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(markParameter.Id, value)
                });

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task ParameterTypeIsNumber_AnyValue_Success()
        {
            // Arrange
            int? anyValue = 5;

            var anotherMark = await api.Marks.CreateMark(folder).Value();
            var anotherMarkParameter = await api.MarkParameters.CreateMarkParameter(anotherMark,
                type: MarkParameterType.Number).Value();

            var stageMark = await api.Stages.CreateStageMark(stage.Id, anotherMark.Id,
               parameterValues: new[]
               {
                    new ParameterValueModel(anotherMarkParameter.Id, anyValue)
               }).Value();

            // Act
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(anotherMarkParameter.Id, anyValue)
                });

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task ParameterTypeIsDictionary_ValidValue_Success()
        {
            // Arrange
            int keyValue = 25;
            int? validValue = keyValue;

            var anotherMark = await api.Marks.CreateMark(folder).Value();
            var anotherMarkParameter = await api.MarkParameters.CreateMarkParameter(anotherMark,
                type: MarkParameterType.Dictionary, availableValues: new[]
                {
                    new KeyValuePair<string, int>("A", keyValue)
                }).Value();

            var stageMark = await api.Stages.CreateStageMark(stage.Id, anotherMark.Id,
              parameterValues: new[]
              {
                    new ParameterValueModel(anotherMarkParameter.Id, validValue)
              }).Value();

            // Act
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(anotherMarkParameter.Id, validValue)
                });

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async Task ParameterTypeIsDictionary_InvalidValue_BadRequestWithExpectedMessage()
        {
            // Arrange
            int keyValue = 25;
            int? invalidValue = 333;

            var anotherMark = await api.Marks.CreateMark(folder).Value();
            var anotherMarkParameter = await api.MarkParameters.CreateMarkParameter(anotherMark,
                type: MarkParameterType.Dictionary, availableValues: new[]
                {
                    new KeyValuePair<string, int>("A", keyValue)
                }).Value();

            var stageMark = await api.Stages.CreateStageMark(stage.Id, anotherMark.Id,
              parameterValues: new[]
              {
                    new ParameterValueModel(anotherMarkParameter.Id, keyValue)
              }).Value();

            // Act
            ActStarted();
            var response = await api.StageMarks.SetParameterValues(stageMark,
                parameterValues: new[]
                {
                    new ParameterValueModel(anotherMarkParameter.Id, invalidValue)
                });

            // Assert
            response.BadRequest(StageMarksServiceValidator.InvalidParameterValues);
        }

        [Fact]
        public async void ByPartMark_MarkDoesNotHasEnabledParamters_Updated()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark.Id).Value();

            await api.MarkParameters.SetEnabled(mark, markParameter, false);

            var stageMark = await api.Stages.CreateStageMark(stage.Id, partMark.Id, parameterValues:
                new ParameterValueModel[]
                {
                    new ParameterValueModel(markParameter.Id, 5)
                }).Value();

            // Act
            var response = await api.StageMarks.SetParameterValues(stageMark,
               parameterValues: new[]
               {
                    new ParameterValueModel(markParameter.Id, 5)
               });

            // Assert
            response.IsSuccessfulCode();
        }

        [Fact]
        public async void ByPartMark_MarkHasEnabledParamters_Updated()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark.Id).Value();

            await api.MarkParameters.SetEnabled(mark, markParameter, true);

            var stageMark = await api.Stages.CreateStageMark(stage.Id, partMark.Id, parameterValues:
                new ParameterValueModel[]
                {
                    new ParameterValueModel(markParameter.Id, 5)
                }).Value();

            // Act
            var response = await api.StageMarks.SetParameterValues(stageMark,
               parameterValues: new[]
               {
                    new ParameterValueModel(markParameter.Id, 5)
               });

            // Assert
            response.IsSuccessfulCode();
        }
    }
}
