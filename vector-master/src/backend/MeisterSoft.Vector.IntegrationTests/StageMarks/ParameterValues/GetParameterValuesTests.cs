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
    public sealed class GetParameterValuesTests : BaseSharedTests
    {
        public GetParameterValuesTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        [Fact]
        public async Task StageMarkCreatedByPartMark_MarkHasParameters_ResultContainsParametersFromParentMark()
        {
            // Arrange
            var folder = await api.Folders.CreateFolder().Value();
            var mark = await api.Marks.CreateMark(folder).Value();
            var partMark = await api.Marks.AddPartMark(mark).Value();
            var markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();
            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();

            var stageMark = await api.Stages.CreateStageMark(stage.Id, partMark.Id,
                parameterValues: new ParameterValueModel(markParameter.Id, 5)).Value();

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            Assert.Contains(parameterValues.Values, value => value.MarkParameterId == markParameter.Id);
        }
    }
}
