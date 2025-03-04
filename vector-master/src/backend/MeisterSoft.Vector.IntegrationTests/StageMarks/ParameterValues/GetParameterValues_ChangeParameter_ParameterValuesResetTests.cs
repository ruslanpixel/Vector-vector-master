using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.StageMarks.ParameterValues
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class GetParameterValues_ChangeParameter_ParameterValuesResetTests : BaseSharedTests
    {
        private MarkParameterModel markParameter;
        private StageMarkModel stageMark;

        public GetParameterValues_ChangeParameter_ParameterValuesResetTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();

            stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new ParameterValueModel(markParameter.Id, 5)).Value();
        }

        [Fact]
        public async Task ChangeName()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, name: "newName");

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeDescription()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, description: "newDescription");

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeType()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, type: MarkParameterType.Dictionary,
                availableValues: new[] { new KeyValuePair<string, int>("A", 5) });

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeAvailableValues_AddItem()
        {
            // Arrange
            var availableValues = new[] { new KeyValuePair<string, int>("A", 5) };
            await api.MarkParameters.UpdateMarkParameter(markParameter, type: MarkParameterType.Dictionary,
                availableValues: availableValues);

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeAvailableValues_ChangeItemKey()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, type: MarkParameterType.Dictionary,
                availableValues: new[] { new KeyValuePair<string, int>("A", 5) });

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeAvailableValues_ChangeItemValue()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, type: MarkParameterType.Dictionary,
                availableValues: new[] { new KeyValuePair<string, int>("A", 5) });

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeAvailableValues_DeleteItem()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, type: MarkParameterType.Dictionary,
                availableValues: new[] { new KeyValuePair<string, int>("A", 5), new KeyValuePair<string, int>("B", 6) });

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeUnit()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, unit: "newUnit");

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeVariableName()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter, variableName: "newVariableName");

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }
    }
}
