using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

using static MeisterSoft.Vector.IntegrationTests.Marks.FormulaTestsConsts;

namespace MeisterSoft.Vector.IntegrationTests.Marks
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class FormulaTests : BaseSharedTests
    {
        private MarkModel mark;

        public FormulaTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            var folder = await api.Folders.CreateFolder().Value();
            mark = await api.Marks.CreateMark(folder).Value();
        }

        [Theory]
        [InlineData("b7 +4*d-5  * (z65/ 5 ^(1))")]
        [InlineData("b7 ++4--d-5  * (((z65/ 5 ^1))")]
        public async Task SetFormula_ValidCharapters_SuccessCode(string formula)
        {
            // Arrange

            // Act
            var response = await api.Marks.SetFormula(mark.Id, formula);

            // Assert
            response.IsSuccessfulCode();
        }

        [Theory]
        [InlineData("\\")]
        [InlineData("!")]
        [InlineData("@")]
        [InlineData("$")]
        [InlineData("%")]
        [InlineData("&")]
        [InlineData("=")]
        [InlineData("россия")]
        public async Task SetIFormula_InvalidCharapters_BadRequestWithExpectedMessage(string formula)
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.SetFormula(mark.Id, formula);

            // Assert
            response.BadRequest(MarkValidator.InvalidFormula);
        }

        [Fact]
        public async Task GetFormula_AfterSetFormula_FormulaEqualsToExpected()
        {
            // Arrange
            await api.Marks.SetFormula(mark.Id, anyValidFormula);

            // Act
            var formulaModel = await api.Marks.GetFormulaData(mark).Value();

            // Assert
            Assert.Equal(anyValidFormula, formulaModel.Formula);
        }

        [Fact]
        public async Task GetFormula_WithoutSet_FormulaIsNullAndIsEnabledFalse()
        {
            // Arrange

            // Act
            var formulaModel = await api.Marks.GetFormulaData(mark).Value();

            // Assert
            Assert.Null(formulaModel.Formula);
            Assert.False(formulaModel.IsEnabled);
        }

        [Fact]
        public async Task GetIsEnabledFormula_WithoutSet_FormulaIsNullAndIsEnabledFalse()
        {
            // Arrange

            // Act
            var isEnabledFormulaModel = await api.Marks.GetFormulaData(mark.Id).Value();

            // Assert
            Assert.False(isEnabledFormulaModel.IsEnabled);
        }

        [Fact]
        public async Task SetFormulaToPartMark_BadRequestWithExpectedMessage()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();

            // Act
            ActStarted();
            var response = await api.Marks.SetFormula(partMark.Id, anyValidFormula);

            // Assert
            response.BadRequest(MarkValidator.IsNotPartMarkMessage);
        }

        [Fact]
        public async Task SetFormula_FormulaIsNull_BadRequestWithExpectedMessage()
        {
            // Arrange
            string formula = null;

            // Act
            ActStarted();
            var response = await api.Marks.SetFormula(mark.Id, formula);

            // Assert
            response.BadRequest(nameof(FormulaModel.Formula));
        }

        [Fact]
        public async Task GetFormulaFromPartMark_ParentMarkHasFormulaAndPartMarkAddedAfterSetFormula_RetrunedFormulaFromParentMark()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();
            await api.Marks.SetFormula(mark.Id, anyValidFormula);

            // Act
            var formulaDataModel = await api.Marks.GetFormulaData(partMark.Id).Value();

            // Assert
            Assert.Equal(anyValidFormula, formulaDataModel.Formula);
            Assert.False(formulaDataModel.IsEnabled);
        }

        [Fact]
        public async Task GetFormulaFromPartMark_ParentMarkDoesNotHasFormula_RetrunedNullFormula()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();

            // Act
            var formulaModel = await api.Marks.GetFormulaData(partMark.Id).Value();

            // Assert
            Assert.Null(formulaModel.Formula);
            Assert.False(formulaModel.IsEnabled);
        }

        [Fact]
        public async Task GetFormulaFromMark_MarkIsDeleted_NotFoundWithExpectedMessage()
        {
            // Arrange
            await api.Marks.DeleteMark(mark.Id);

            // Act
            ActStarted();
            var response = await api.Marks.GetFormulaData(mark.Id);

            // Assert
            response.EntityNotFound<Mark>(mark.Id);
        }

        [Fact]
        public async Task GetFormulaFromPartMark_PartMarkIsDeleted_NotFoundWithExpectedMessage()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();
            await api.Marks.DeleteLastPartMark(mark.Id);

            // Act
            ActStarted();
            var response = await api.Marks.GetFormulaData(partMark.Id);

            // Assert
            response.EntityNotFound<Mark>(partMark.Id);
        }

        [Fact]
        public async Task SetFormulaToMark_MarkIsDeleted_NotFoundWithExpectedMessage()
        {
            // Arrange
            await api.Marks.DeleteMark(mark.Id);

            // Act
            ActStarted();
            var response = await api.Marks.SetFormula(mark.Id, anyValidFormula);

            // Assert
            response.EntityNotFound<Mark>(mark.Id);
        }

        [Fact]
        public async Task SetFormulaToPartMark_PartMarkIsDeleted_NotFoundWithExpectedMessage()
        {
            // Arrange
            var partMark = await api.Marks.AddPartMark(mark).Value();
            await api.Marks.DeleteLastPartMark(mark.Id);

            // Act
            ActStarted();
            var response = await api.Marks.SetFormula(partMark.Id, anyValidFormula);

            // Assert
            response.EntityNotFound<Mark>(partMark.Id);
        }
    }
}
