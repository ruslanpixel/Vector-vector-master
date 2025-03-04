using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

using static MeisterSoft.Vector.IntegrationTests.Marks.FormulaTestsConsts;

namespace MeisterSoft.Vector.IntegrationTests.Marks
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class FormulaWhenNonexistentMarkTests : BaseSharedTests
    {
        private static readonly Guid nonexistentMarkId = Guid.NewGuid();

        public FormulaWhenNonexistentMarkTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        [Fact]
        public async Task GetFormulaData_NonexistentMark_BadRequestWithExpectedMessage()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.GetFormulaData(nonexistentMarkId);

            // Assert
            response.EntityNotFound<Mark>(nonexistentMarkId);
        }

        [Fact]
        public async Task SetFormula_NonexistentMark_BadRequestWithExpectedMessage()
        {
            // Arrange

            // Act
            ActStarted();
            var response = await api.Marks.SetFormula(nonexistentMarkId, anyValidFormula);

            // Assert
            response.EntityNotFound<Mark>(nonexistentMarkId);
        }
    }
}
