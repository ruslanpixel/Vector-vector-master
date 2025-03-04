using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Stages
{
    public class ChangeParentStageTests : BaseTests
    {
        private Guid projectId;

        private static readonly JToken anyTree = JToken.Parse("{ object: \"string\" }");

        public ChangeParentStageTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            projectId = await api.Projects.CreateProject(counterpartyId).Id();
        }

        //---SetParent-------------------------------------------------------------------------------------------------

        [Fact]
        public async void SetParent_General()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            // Act
            var response = await SetParent(
                stageId: stageId,
                newParantStageId: newRootStageId,
                oldParentStageId: oldRootStageId);

            // Assert
            ResponseAssert.Ok(response);

            var updatedStage = await api.Stages.GetStageById(stageId).Value();

            Assert.Equal(newRootStageId, updatedStage.ParentId);
        }

        [Fact]
        public async void SetParent_NonexistentStageId_NotFound()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            Guid nonexistentStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await SetParent(
                stageId: nonexistentStageId,
                newParantStageId: newRootStageId,
                oldParentStageId: oldRootStageId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void SetParent_NonexistentOldParentStageId_NotFound()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            Guid nonexistentOldStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await SetParent(
                stageId: stageId,
                newParantStageId: newRootStageId,
                oldParentStageId: nonexistentOldStageId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void SetParent_NonexistentNewParentStageId_NotFound()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            Guid nonexistentNewStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await SetParent(
                stageId: stageId,
                newParantStageId: nonexistentNewStageId,
                oldParentStageId: oldRootStageId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void SetParent_OldParentNotEquealCurrentParent_BadRequest()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            Guid notEqualCurrentParentStageId = await api.Stages.CreateStage(projectId).Id();

            // Act
            ActStarted();
            var response = await SetParent(
                stageId: stageId,
                newParantStageId: newRootStageId,
                oldParentStageId: notEqualCurrentParentStageId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void SetParent_NewParentBelongAnotherProject_NotFound()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            Guid anotherProjectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid anotherNewRootStageId = await api.Stages.CreateStage(anotherProjectId).Id();

            // Act
            ActStarted();
            var response = await SetParent(
                stageId: stageId,
                newParantStageId: anotherNewRootStageId,
                oldParentStageId: oldRootStageId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void SetParent_NewParentHasStartDateLess_BadRequest()
        {
            // Arrange
            var newStageToCreate = ModelFactory.Create<CreateStageModel>();
            newStageToCreate.StartDate = newStageToCreate.StartDate.AddDays(1);
            newStageToCreate.EndDate = newStageToCreate.EndDate.AddDays(-1);

            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId, newStageToCreate).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            // Act
            ActStarted();
            var response = await SetParent(
                stageId: stageId,
                newParantStageId: newRootStageId,
                oldParentStageId: oldRootStageId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void SetParent_NewParentHasStartDateMore_BadRequest()
        {
            // Arrange
            var newStageToCreate = ModelFactory.Create<CreateStageModel>();
            newStageToCreate.StartDate = newStageToCreate.StartDate.AddDays(1);
            newStageToCreate.EndDate = newStageToCreate.EndDate.AddDays(-1);

            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid newRootStageId = await api.Stages.CreateStage(projectId, newStageToCreate).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            // Act
            ActStarted();
            var response = await SetParent(
                stageId: stageId,
                newParantStageId: newRootStageId,
                oldParentStageId: oldRootStageId);

            // Assert
            ResponseAssert.BadRequest(response);
        }


        //---SetParentToRoot-------------------------------------------------------------------------------------------

        [Fact]
        public async void SetParentToRoot_General()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            // Act
            var response = await SetParentToRoot(
                stageId: stageId,
                oldParentStageId: oldRootStageId);

            // Assert
            ResponseAssert.Ok(response);

            var updatedStage = await api.Stages.GetStageById(stageId).Value();

            Assert.NotEqual(oldRootStageId, updatedStage.ParentId);
        }

        [Fact]
        public async void SetParentToRoot_NonexistentOldParentStageId_NotFound()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            Guid nonexistentOldParentStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await SetParentToRoot(
                stageId: stageId,
                oldParentStageId: nonexistentOldParentStageId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void SetParentToRoot_OldParentNotEqualCurrent_BadRequest()
        {
            // Arrange
            Guid oldRootStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId, oldRootStageId).Id();

            Guid anotherStageId = await api.Stages.CreateStage(projectId).Id();

            // Act
            ActStarted();
            var response = await SetParentToRoot(
                stageId: stageId,
                oldParentStageId: anotherStageId);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        //---SetParentFromRoot-----------------------------------------------------------------------------------------

        [Fact]
        public async void SetParentFromRoot_General()
        {
            // Arrange
            Guid newParentStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            // Act
            var response = await SetParentFromRoot(
                 stageId: stageId,
                 newParantStageId: newParentStageId);

            // Assert
            ResponseAssert.Ok(response);

            var updatedStage = await api.Stages.GetStageById(stageId).Value();

            Assert.Equal(newParentStageId, updatedStage.ParentId);
        }

        [Fact]
        public async void SetParentFromRoot_NonexistentNewParentStageId_NotFound()
        {
            // Arrange
            Guid newParentStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            Guid nonexistentNewParentStageId = Guid.NewGuid();

            // Act
            ActStarted();
            var response = await SetParentFromRoot(
                 stageId: stageId,
                 newParantStageId: nonexistentNewParentStageId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void SetParentFromRoot_NewParentBelongAnotherProject_NotFound()
        {
            // Arrange
            Guid newParentStageId = await api.Stages.CreateStage(projectId).Id();
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            Guid anotherProjectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid anotherNewRootStageId = await api.Stages.CreateStage(anotherProjectId).Id();

            // Act
            ActStarted();
            var response = await SetParentFromRoot(
                 stageId: stageId,
                 newParantStageId: anotherNewRootStageId);

            // Assert
            ResponseAssert.NotFound(response);
        }

        [Fact]
        public async void ChangeParent_CurrentStageIsNormalAndNewParentIsSpecial_BadRequest()
        {
            // Arrange
            Guid rootStageId1 = await api.Stages.CreateStage(projectId).Id();
            Guid rootStageId2 = await api.Stages.CreateStage(projectId).Id();

            Guid parentNormalStageId = await api.Stages.CreateStage(projectId, rootStageId1).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid newParentSpecialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, rootStageId2).Id();

            Guid testedStageId = await api.Stages.CreateStage(projectId, parentNormalStageId).Id();

            // Act
            ActStarted();
            var response = await api.Projects.ChangeTreeParents(
                new ChangeStagesTreeParentsModel
                {
                    ProjectId = projectId,
                    Tree = anyTree,
                    ParentMoves = new[]
                    {
                        new ParentMoveModel
                        {
                            StageId = testedStageId,
                            NewParentStageId = newParentSpecialStageId,
                            OldParentStageId = parentNormalStageId
                        },
                    }
                });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async void ChangeParent_CurrentStageIsSpecialAndNewParentIsRoot_BadRequest()
        {
            // Arrange
            Guid stageId = await api.Stages.CreateStage(projectId).Id();

            var specialStageToCreate = ModelFactory.Create<CreateStageModel>();
            specialStageToCreate.IsSpecial = true;
            Guid specialStageId = await api.Stages.CreateStage(projectId, specialStageToCreate, stageId).Id();

            // Act
            ActStarted();
            var response = await api.Projects.ChangeTreeParents(
                new ChangeStagesTreeParentsModel
                {
                    ProjectId = projectId,
                    Tree = anyTree,
                    ParentMoves = new[]
                    {
                        new ParentMoveModel
                        {
                            StageId = specialStageId,
                            NewParentStageId = null,
                            OldParentStageId = stageId
                        },
                    }
                });

            // Assert
            ResponseAssert.BadRequest(response);
        }

        public async Task<Response> SetParent(Guid stageId, Guid newParantStageId, Guid oldParentStageId)
        {
            return await api.Projects.ChangeTreeParents(new ChangeStagesTreeParentsModel
            {
                ProjectId = projectId,
                Tree = anyTree,
                ParentMoves = new ParentMoveModel[1]
                {
                    new ParentMoveModel
                    {
                        StageId = stageId,
                        NewParentStageId = newParantStageId,
                        OldParentStageId = oldParentStageId
                    }
                }
            });
        }

        public async Task<Response> SetParentFromRoot(Guid stageId, Guid newParantStageId)
        {
            return await api.Projects.ChangeTreeParents(new ChangeStagesTreeParentsModel
            {
                ProjectId = projectId,
                Tree = anyTree,
                ParentMoves = new ParentMoveModel[1]
                {
                    new ParentMoveModel
                    {
                        StageId = stageId,
                        NewParentStageId = newParantStageId,
                        OldParentStageId = null
                    }
                }
            });
        }

        public async Task<Response> SetParentToRoot(Guid stageId, Guid oldParentStageId)
        {
            return await api.Projects.ChangeTreeParents(new ChangeStagesTreeParentsModel
            {
                ProjectId = projectId,
                Tree = anyTree,
                ParentMoves = new ParentMoveModel[1]
                {
                    new ParentMoveModel
                    {
                        StageId = stageId,
                        NewParentStageId = null,
                        OldParentStageId = oldParentStageId
                    }
                }
            });
        }
    }
}
