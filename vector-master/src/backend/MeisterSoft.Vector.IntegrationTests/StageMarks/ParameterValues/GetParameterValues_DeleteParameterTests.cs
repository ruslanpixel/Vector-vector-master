using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.StageMarks.ParameterValues
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class GetParameterValues_DeleteParameterTests : BaseSharedTests
    {
        private MarkModel mark;
        private MarkParameterModel markParameter;
        private StageMarkModel stageMark;

        public GetParameterValues_DeleteParameterTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();
            markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();

            stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id,
                parameterValues: new ParameterValueModel(markParameter.Id, 5)).Value();
        }

        [Fact]
        public async Task DeleteParameter_ParameterValuesDoesNotExists()
        {
            // Arrange
            await api.MarkParameters.DeleteMarkParameter(markParameter.Id);

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Empty(parameterValues.Values);
        }
    }
}
