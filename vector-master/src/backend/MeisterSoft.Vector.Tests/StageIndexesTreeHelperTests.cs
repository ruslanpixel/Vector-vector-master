using MeisterSoft.Vector.Application.LaborAccounting.Services;
using System;
using System.Linq;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public sealed class StageIndexesTreeHelperTests
    {
        private readonly StageIndexesTreeHelper helper = new StageIndexesTreeHelper();

        [Fact]
        public void EmptyChildren_IndexesNull()
        {
            // Arrange
            Guid stageId = Guid.NewGuid();
            StageIndexElementModel[] children = new StageIndexElementModel[0];

            // Act
            var result = helper.GetIndexes(stageId, children);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void ChildrenHasRootStage_ContainsSingleIndexAndIndexEqualToExpected()
        {
            // Arrange
            int expectedIndex = 1;
            Guid stageId = Guid.NewGuid();
            StageIndexElementModel[] children = new StageIndexElementModel[]
            {
                  new StageIndexElementModel(Guid.NewGuid()),
                new StageIndexElementModel(stageId) // it's expectedIndex
            };

            // Act
            var result = helper.GetIndexes(stageId, children);

            // Assert
            Assert.Single(result);
            Assert.Equal(expectedIndex, result[0]);
        }

        [Fact]
        public void ChildrenHasStageInChild_ContainsTwoIndexesAndIndexesEqualToExpected()
        {
            // Arrange
            int expectedRootIndex = 1;
            int expectedIndex = 1;
            Guid stageId = Guid.NewGuid();
            StageIndexElementModel[] children = new StageIndexElementModel[]
            {
                new StageIndexElementModel(Guid.NewGuid()),
                new StageIndexElementModel(Guid.NewGuid()) // it's expectedRootIndex
                {
                    Children = new StageIndexElementModel[]
                    {
                         new StageIndexElementModel(Guid.NewGuid()),
                         new StageIndexElementModel(stageId)
                    }
                }
            };

            // Act
            var result = helper.GetIndexes(stageId, children);

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal(expectedRootIndex, result[0]);
            Assert.Equal(expectedIndex, result[1]);
        }

        [Fact]
        public void TreeNotEmptyAndContainsInnerElements_IndexesIsNull()
        {
            // Arrange
            Guid stageId = Guid.NewGuid();
            StageIndexElementModel[] children = new StageIndexElementModel[]
            {
                new StageIndexElementModel(Guid.NewGuid()),
                new StageIndexElementModel(Guid.NewGuid())
                {
                    Children = new StageIndexElementModel[]
                    {
                         new StageIndexElementModel(Guid.NewGuid()),
                         new StageIndexElementModel(Guid.NewGuid())
                    }
                }
            };

            // Act
            var result = helper.GetIndexes(stageId, children);

            // Assert
            Assert.Null(result);
        }
    }
}
