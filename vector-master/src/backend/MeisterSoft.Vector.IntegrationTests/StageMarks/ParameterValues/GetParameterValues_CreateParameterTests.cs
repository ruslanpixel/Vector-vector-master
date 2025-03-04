using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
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
    public sealed class GetParameterValues_CreateParameterTests : BaseSharedTests
    {
        private MarkModel mark;
        private StageMarkModel stageMark;

        public GetParameterValues_CreateParameterTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage = await api.Stages.CreateStage(project).Value();

            stageMark = await api.Stages.CreateStageMark(stage.Id, mark.Id).Value();
        }

        [Fact]
        public async Task CreateParameter_ParameterValueExistsWithResetValue()
        {
            // Arrange
            var markParameter = await api.MarkParameters.CreateMarkParameter(mark).Value();

            // Act
            var parameterValues = await api.StageMarks.GetParameterValues(stageMark.Id).Value();

            // Assert
            var parameterValue = parameterValues.Values.FirstOrDefault();

            Assert.NotNull(parameterValue);

            Assert.Equal(markParameter.Id, parameterValue.MarkParameterId);
            Assert.Null(parameterValue.Value);
        }
    }
}
