using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.LaborPrediction.Models;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Application.Models.StageMasks.ParameterValues;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Marks.Check
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class CheckTests : BaseSharedTests
    {
        public MarkModel mark;
        public IReadOnlyList<StageMarkModel> stageMarks;
        public IReadOnlyList<MarkParameterModel> markParameters;

        public CheckTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var formula = "a+b";
            var folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();
            var markParameter1 = await api.MarkParameters.CreateMarkParameter(mark, variableName: "a").Value();
            var markParameter2 = await api.MarkParameters.CreateMarkParameter(mark, variableName: "b").Value();
            markParameters = new List<MarkParameterModel>
            {
                markParameter1,
                markParameter2
            };

            await api.Marks.SetFormula(mark.Id, formula);
            await api.Marks.SetIsEnabledFormula(mark.Id, true);

            var project = await api.Projects.CreateProject(counterpartyId).Value();
            var stage1 = await api.Stages.CreateStage(project).Value();
            var stage2 = await api.Stages.CreateStage(project).Value();
            var stage3 = await api.Stages.CreateStage(project).Value();

            var stageMark1 = await api.Stages.CreateStageMark(stage1.Id, mark.Id, parameterValues:
                new ParameterValueModel[]
                {
                    new ParameterValueModel(markParameter1.Id, 5),
                    new ParameterValueModel(markParameter2.Id, 3)
                }).Value();
            var stageMark2 = await api.Stages.CreateStageMark(stage2.Id, mark.Id, parameterValues:
                new ParameterValueModel[]
                {
                    new ParameterValueModel(markParameter1.Id, 4),
                    new ParameterValueModel(markParameter2.Id, 8)
                }).Value();
            var stageMark3 = await api.Stages.CreateStageMark(stage3.Id, mark.Id, parameterValues:
                new ParameterValueModel[]
                {
                    new ParameterValueModel(markParameter1.Id, 14),
                    new ParameterValueModel(markParameter2.Id, 25)
                }).Value();
            stageMarks = new List<StageMarkModel>
            {
                stageMark1,
                stageMark2,
                stageMark3,
            };

            await api.StageMarks.SetStatus(stageMark1, StageMarkStatus.InProgress);
            await api.StageMarks.SetStatus(stageMark1, StageMarkStatus.Done);
            await api.StageMarks.SetStatus(stageMark2, StageMarkStatus.InProgress);
            await api.StageMarks.SetStatus(stageMark2, StageMarkStatus.Done);
            await api.StageMarks.SetStatus(stageMark3, StageMarkStatus.InProgress);
            await api.StageMarks.SetStatus(stageMark3, StageMarkStatus.Done);

        }

        [Fact]
        public async Task Check_ValidModel_DoesNotContainsErrorsAndSucceessFlag()
        {
            // Arrange
          

            // Act
            var checkModel = await api.Marks.CheckModel(mark.Id).Value();

            // Assert
            Assert.True(checkModel.Success);
            Assert.Empty(checkModel.Errors);
        }

        [Fact]
        public async Task Check_StageMarksCountLessThenReqeired_ErrorExqualToExpected()
        {
            // Arrange
            await api.StageMarks.DeleteStageMark(stageMarks[0].Id);

            // Act
            var checkModel = await api.Marks.CheckModel(mark.Id).Value();

            // Assert
            Assert.False(checkModel.Success);
            Assert.Contains(checkModel.Errors, error => error.Type == ViewErrorType.TooFewSamples);
        }

        [Fact]
        public async Task Check_StageMarkHasEnabledNotSetParameter_ErrorExqualToExpected()
        {
            // Arrange
            await api.MarkParameters.SetEnabled(mark, markParameters[0], false);
            await api.StageMarks.SetParameterValues(stageMarks[0], parameterValues:
                new ParameterValueModel[]
                {
                    new ParameterValueModel(markParameters[0].Id, null),
                    new ParameterValueModel(markParameters[1].Id, 3)
                });
            await api.MarkParameters.SetEnabled(mark, markParameters[0], true);

            // Act
            var checkModel = await api.Marks.CheckModel(mark.Id).Value();

            // Assert
            Assert.False(checkModel.Success);
            Assert.Contains(checkModel.Errors, error => error.Type == ViewErrorType.SamplesWithEmptyParameters);
        }
    }
}
