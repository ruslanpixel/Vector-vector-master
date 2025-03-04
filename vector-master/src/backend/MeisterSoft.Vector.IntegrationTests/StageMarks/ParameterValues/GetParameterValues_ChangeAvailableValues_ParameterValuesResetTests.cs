using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.StageMarks.ParameterValues
{

    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class GetParameterValues_ChangeAvailableValues_ParameterValuesResetTests : BaseSharedTests
    {
        private readonly AvailableValuesContainer availableValuesContainer = new AvailableValuesContainer();

        private MarkParameterModel markParameter;
        private StageMarkModel stageMark;

        public GetParameterValues_ChangeAvailableValues_ParameterValuesResetTests(
            ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            markParameter = await api.MarkParameters.CreateMarkParameter(mark,
                type: MarkParameterType.Dictionary, availableValues: availableValuesContainer.GetOrigin()).Value();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();

            stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new ParameterValueModel(markParameter.Id, 5)).Value();
        }

        [Fact]
        public async Task AddItem()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter,
                availableValues: availableValuesContainer.WithAddedItem());

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeItemKey()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter,
                availableValues: availableValuesContainer.WithChangedItemKey());

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeItemValue()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter,
                availableValues: availableValuesContainer.WithChangedItemValue());

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task ChangeItemKeyAndValue()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter,
                availableValues: availableValuesContainer.WithChangedItemKeyAndValue());

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }

        [Fact]
        public async Task DeleteItem()
        {
            // Arrange
            await api.MarkParameters.UpdateMarkParameter(markParameter,
                availableValues: availableValuesContainer.WithDeletedItem());

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Null(parameterValues.Values.First().Value);
        }
    }
}
