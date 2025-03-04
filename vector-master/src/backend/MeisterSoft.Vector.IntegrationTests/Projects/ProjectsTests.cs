using FluentAssertions;
using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Common.Pagination.Consts;
using MeisterSoft.Common.Pagination.Models;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.IntegrationTests.FluentAssertions;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.Projects
{
    public class ProjectsTests : BaseTests
    {
        private const int projectsCountToPagination = 101;

        public ProjectsTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async void GetAllProjects_AfterCreated3Projects_AllProjectsReceived()
        {
            ProjectGetModel project1 = (await api.Projects.CreateProject(counterpartyId)).Value;
            ProjectGetModel project2 = (await api.Projects.CreateProject(counterpartyId)).Value;
            ProjectGetModel project3 = (await api.Projects.CreateProject(counterpartyId)).Value;

            var response = await api.Projects.GetAllList();
            var allProjects = response.Value;

            Assert.True(AllProjectsReceived(allProjects, project1.Id, project2.Id, project3.Id));
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async void CreateProject_ExistsIn_GetAllProjects()
        {
            ProjectGetModel project1 = (await api.Projects.CreateProject(counterpartyId)).Value;

            var response = await api.Projects.GetAllList();
            var allProjects = response.Value;

            Assert.True(AllProjectsReceived(allProjects, project1.Id));
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async void CreateProject_Name_Null_BadRequest()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            projectToCreate.Name = null;

            ActStarted();
            var response = await api.Projects.CreateProject(projectToCreate);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void CreateProject_Code_Null_BadRequest()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            projectToCreate.Code = null;

            ActStarted();
            var response = await api.Projects.CreateProject(projectToCreate);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Code", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void CreateProject_Income_Minus_1_BadRequest()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            projectToCreate.Income = -1;

            ActStarted();
            var response = await api.Projects.CreateProject(projectToCreate);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Income", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public async void CreateProject_Income_Minus_2987_BadRequest()
        {
            var project = ModelFactory.Create<ProjectPostModel>();
            project.Customer = new CounterpartyModel { Id = counterpartyId };
            project.Income = -2987;

            ActStarted();
            var response = await api.Projects.CreateProject(project);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("Income", response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        [Theory]
        [InlineData(255, HttpStatusCode.Created)]
        [InlineData(256, HttpStatusCode.Created)]
        public async void CreateProject_Code_MaxLength(int length, HttpStatusCode expectedCode)
        {
            var project = ModelFactory.Create<ProjectPostModel>();
            project.Customer = new CounterpartyModel { Id = counterpartyId };
            project.Code = new string('x', length);

            var response = await api.Projects.CreateProject(project);

            Assert.Equal(expectedCode, response.Code);
        }

        [Fact]
        public async void CreateProject_Code_MaxLength_BadRequest()
        {
            var project = ModelFactory.Create<ProjectPostModel>();
            project.Customer = new CounterpartyModel { Id = counterpartyId };
            project.Code = new string('x', 257);

            ActStarted();
            var response = await api.Projects.CreateProject(project);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void CreateProject_StartDataBetterEndData()
        {
            var project = ModelFactory.Create<ProjectPostModel>();
            project.Customer = new CounterpartyModel { Id = counterpartyId };

            project.StartDate = project.StartDate.Value.AddYears(3);

            ActStarted();
            var response = await api.Projects.CreateProject(project);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void GetProjectById_AfterCreatedProject_Compare()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            ProjectGetModel project = await api.Projects.CreateProject(projectToCreate).Value();

            var response = await api.Projects.GetProjectsById(project.Id);
            ProjectGetModel projectGetViewModel = response.Value;

            Assert.True(EqualProjects(projectToCreate, projectGetViewModel));
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        [Fact]
        public async void GetProjectById_NonexistentProject_NotFound()
        {
            ActStarted();
            var projectResponse = await api.Projects.GetProjectsById(data.nonexistentGuid);

            Assert.Equal(HttpStatusCode.NotFound, projectResponse.Code);
        }

        [Fact]
        public async void GetProjectById_ProjectWithStages_ExpectedAvailablePeriod()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();

            var stageToCreate1 = ModelFactory.Create<CreateStageModel>();
            stageToCreate1.StartDate = project.StartDate.AddDays(3);
            stageToCreate1.EndDate = project.EndDate.AddDays(-3);
            var stage1 = await api.Stages.CreateStage(project.Id, stageToCreate1).Value();

            var stageToCreate2 = ModelFactory.Create<CreateStageModel>();
            stageToCreate2.StartDate = project.StartDate.AddDays(5);
            stageToCreate2.EndDate = project.EndDate.AddDays(-5);
            var stage2 = await api.Stages.CreateStage(project.Id, stageToCreate2).Value();

            // Act
            var reveivedProject = await api.Projects.GetProjectsById(project.Id).Value();

            //Assert
            Assert.Equal(stageToCreate1.StartDate, reveivedProject.AvailableDateRange.Start);
            Assert.Equal(stageToCreate1.EndDate, reveivedProject.AvailableDateRange.End);
        }

        [Fact]
        public async void GetProjectById_ProjectWithDeletedStages_ItNotInfluenceToAvailablePeriod()
        {
            // Arrange
            var project = await api.Projects.CreateProject(counterpartyId).Value();

            var stageToCreate1 = ModelFactory.Create<CreateStageModel>();
            stageToCreate1.StartDate = project.StartDate.AddDays(3);
            stageToCreate1.EndDate = project.EndDate.AddDays(-3);
            var stage1 = await api.Stages.CreateStage(project.Id, stageToCreate1).Value();

            var stageToCreate2 = ModelFactory.Create<CreateStageModel>();
            stageToCreate2.StartDate = project.StartDate.AddDays(5);
            stageToCreate2.EndDate = project.EndDate.AddDays(-5);
            var stage2 = await api.Stages.CreateStage(project.Id, stageToCreate2).Value();

            await api.Stages.DeleteStage(stage1.Id);

            // Act
            var reveivedProject = await api.Projects.GetProjectsById(project.Id).Value();

            //Assert
            Assert.Equal(stageToCreate2.StartDate, reveivedProject.AvailableDateRange.Start);
            Assert.Equal(stageToCreate2.EndDate, reveivedProject.AvailableDateRange.End);
        }

        [Fact]
        public async void UpdateProject_Name_Null_BadRequst()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            ProjectGetModel project = (await api.Projects.CreateProject(projectToCreate)).Value;
            ProjectPutModel projectToUpdate = projectToCreate.ToUpdate();

            projectToUpdate.Name = null;

            ActStarted();
            var response = await api.Projects.UpdateProject(project.Id, projectToUpdate);

            Assert.Contains("Name", response.Content, StringComparison.InvariantCultureIgnoreCase);
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateProject_Code_Null_BadRequst()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            ProjectGetModel project = (await api.Projects.CreateProject(projectToCreate)).Value;
            ProjectPutModel projectToUpdate = projectToCreate.ToUpdate();

            projectToUpdate.Code = null;

            ActStarted();
            var response = await api.Projects.UpdateProject(project.Id, projectToUpdate);

            Assert.Contains("Code", response.Content, StringComparison.InvariantCultureIgnoreCase);
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Theory]
        [InlineData(255, HttpStatusCode.NoContent)]
        [InlineData(256, HttpStatusCode.NoContent)]
        public async void UpdateProject_Code_MaxLength(int length, HttpStatusCode expectedCode)
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            ProjectGetModel project = (await api.Projects.CreateProject(projectToCreate)).Value;
            ProjectPutModel projectToUpdate = projectToCreate.ToUpdate();

            projectToUpdate.Code = new string('x', length);

            var response = await api.Projects.UpdateProject(project.Id, projectToUpdate);

            Assert.Equal(expectedCode, response.Code);
        }

        [Fact]
        public async void UpdateProject_Code_MaxLength_BadRequest()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            ProjectGetModel project = (await api.Projects.CreateProject(projectToCreate)).Value;
            ProjectPutModel projectToUpdate = projectToCreate.ToUpdate();

            projectToUpdate.Code = new string('x', 257);

            ActStarted();
            var response = await api.Projects.UpdateProject(project.Id, projectToUpdate);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void UpdateProject_StartDataBetterEndData_BadRequest()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            ProjectGetModel project = (await api.Projects.CreateProject(projectToCreate)).Value;
            ProjectPutModel projectToUpdate = projectToCreate.ToUpdate();

            projectToUpdate.StartDate = projectToUpdate.StartDate.Value.AddYears(3);

            ActStarted();
            var response = await api.Projects.UpdateProject(project.Id, projectToUpdate);

            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async void SetManager_NonExistsId_NotFound()
        {
            Guid nonexistentManagerId = Guid.NewGuid();

            ProjectGetModel project = (await api.Projects.CreateProject(counterpartyId)).Value;

            ActStarted();
            var patchResponse = await api.Projects.SetManager(project.Id, nonexistentManagerId);

            Assert.Equal(HttpStatusCode.NotFound, patchResponse.Code);
        }

        [Fact]
        public async void SetManager_NormalId_NoContentAndManagerSet()
        {
            ProjectGetModel project = (await api.Projects.CreateProject(counterpartyId)).Value;

            var rsponse = await api.Projects.SetManager(project.Id, Users.Manager2.Id);

            Assert.Equal(HttpStatusCode.NoContent, rsponse.Code);

            ProjectGetModel patchedProject = (await api.Projects.GetProjectsById(project.Id)).Value;

            Assert.Contains(Users.Manager2.Id, patchedProject.AllowedUserIds);
        }

        private static void AssertProjectsOrderedByCreatedDate(IEnumerable<ProjectGetModel> projects)
        {
            Assert.True(projects.Select(p => p.CreatedDate).SequenceEqual(projects.OrderBy(p => p.CreatedDate).Select(p => p.CreatedDate)));
        }

        //todo: восстановить
        [Fact(Skip = "Skipped")]
        public async Task GetTotalBalance_Normal_CheckSums()
        {
            decimal expectedIncomes =
                data.Projects.projectToCreate1.Income.Value +
                data.Incomes.income1.Amount +
                data.Incomes.income2.Amount;

            decimal expectedExpenses =
                data.Expenses.expense1.Amount +
                data.Expenses.expense2.Amount;

            //Arrange
            Guid projectId1 = (await api.Projects.CreateProject(data.Projects.projectToCreate1)).Value.Id;
            await api.Projects.SetManager(projectId1, Users.Tester.Id);
            Guid stageId1 = (await api.Stages.CreateStage(projectId1, data.Stages.stage1)).Value.Id;
            await api.Incomes.CreateIncome(stageId1, data.Incomes.income1);
            await api.Expenses.CreateExpense(stageId1, data.Expenses.expense1);
            Guid stageId2 = (await api.Stages.CreateStage(projectId1, data.Stages.stage2)).Value.Id;
            await api.Incomes.CreateIncome(stageId2, data.Incomes.income2);
            await api.Expenses.CreateExpense(stageId2, data.Expenses.expense2);

            //этот проект и его данные не должны влиять на результат
            Guid projectId2 = (await api.Projects.CreateProject(data.Projects.projectToCreate2)).Value.Id;
            await api.Projects.SetManager(projectId2, Users.Tester.Id);
            Guid stageId3 = (await api.Stages.CreateStage(projectId2, data.Stages.stage3)).Value.Id;
            await api.Incomes.CreateIncome(stageId3, data.Incomes.income1);
            await api.Expenses.CreateExpense(stageId3, data.Expenses.expense1);

            //Act
            var response = await api.Analytics.GetTotalBalance(projectId1);

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.Code);

            TotalBalanceModel totalBalance = response.Value;

            Assert.Equal(expectedIncomes, totalBalance.TotalIncomes);
            Assert.Equal(expectedExpenses, totalBalance.TotalExpenses);
        }

        [Fact]
        public async void GetAllList_AfterCreated_CheckCodeAndAllProjectsReceived()
        {
            Guid projectId1 = await api.Projects.CreateProject(counterpartyId).Id();
            Guid projectId2 = await api.Projects.CreateProject(counterpartyId).Id();
            Guid projectId3 = await api.Projects.CreateProject(counterpartyId).Id();

            var response = await api.Projects.GetAllList();

            Assert.Equal(HttpStatusCode.OK, response.Code);
            Assert.Equal(3, response.Value.Count());
            Assert.Contains(projectId1, response.Value.Select(p => p.Id));
            Assert.Contains(projectId2, response.Value.Select(p => p.Id));
            Assert.Contains(projectId3, response.Value.Select(p => p.Id));
        }

        [Fact]
        public async Task GetAllList_CurrentUserHasOnlyOneProjectManager_PorjectListFilteredByOwner()
        {
            // Arrange
            await api.Auth.Login(Users.Economist);
            var ownProject = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(ownProject.Id, Users.ProjectManager1.Id);
            var anotherProejct = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(anotherProejct.Id, Users.ProjectManager2.Id);

            // Act
            await api.Auth.Login(Users.ProjectManager1);
            var projectsList = await api.Projects.GetAllList().Value();

            // Assert
            projectsList.Should().ContainProject(ownProject);
            projectsList.Should().DoesNotContainProject(anotherProejct);
        }

        [Fact]
        public async Task GetAllList_CurrentUserHasManyRolesWithProjectManager_ProjectListContainsAll()
        {
            // Arrange
            await api.Auth.Login(Users.Economist);
            var ownProject = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(ownProject.Id, Users.Tester.Id);
            var anotherProejct = await api.Projects.CreateProject(counterpartyId).Value();
            await api.Projects.SetManager(anotherProejct.Id, Users.ProjectManager1.Id);

            // Act
            await api.Auth.Login(Users.Tester);
            var projectsList = await api.Projects.GetAllList().Value();

            // Assert
            projectsList.Should().ContainProjects(ownProject, anotherProejct);
        }

        [Fact]
        public async Task GetAllList_OrderByDescending_ByCreatedDate()
        {
            // Arrange
            var project1 = await api.Projects.CreateProject(counterpartyId).Value();
            var project2 = await api.Projects.CreateProject(counterpartyId).Value();

            // Act
            var projectsList = await api.Projects.GetAllList().Value();

            // Assert
            projectsList.Should().OrderByDescending(project => project.CreatedDate);
        }

        [Fact]
        public async void GetAllList_AfterCreated_AllFieldsOfProjectCorrectlyFilled()
        {
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

            Guid projectId = await api.Projects.CreateProject(projectToCreate).Id();

            var response = await api.Projects.GetAllList();

            var recivedProject = response.Value.First();

            Assert.Equal(projectId, recivedProject.Id);
            Assert.Equal(projectToCreate.Name, recivedProject.Name);
            Assert.Equal(projectToCreate.ContractNumber, recivedProject.ContractNumber);
            Assert.Equal(projectToCreate.StartDate, recivedProject.DateRange.Start);
            Assert.Equal(projectToCreate.EndDate, recivedProject.DateRange.End);
            Assert.NotEqual(default(DateTime), recivedProject.CreatedDate);
            Assert.Equal(Users.Tester.Id, recivedProject.CreatedById);
            Assert.Equal(projectToCreate.Customer.Id, recivedProject.CustomerId);
        }

        [Fact]
        public async void Tree_AfterCreatedStages_Compare()
        {
            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            StageModel stage1 = (await api.Stages.CreateStage(projectId)).Value;
            StageModel stage2 = (await api.Stages.CreateStage(projectId)).Value;
            StageModel stage3 = (await api.Stages.CreateStage(projectId)).Value;

            StageModel childStage11 = (await api.Stages.CreateStage(projectId, stage1.Id)).Value;
            StageModel childStage12 = (await api.Stages.CreateStage(projectId, stage1.Id)).Value;
            StageModel childStage21 = (await api.Stages.CreateStage(projectId, stage2.Id)).Value;
            StageModel childStage111 = (await api.Stages.CreateStage(projectId, childStage11.Id)).Value;

            var stageNotes = (await api.Projects.GetStagesTree(projectId)).Value;

            var createdStage1 = stageNotes.FirstOrDefault(s => s.Id == stage1.Id);
            var createdStage2 = stageNotes.FirstOrDefault(s => s.Id == stage2.Id);
            var createdStage3 = stageNotes.FirstOrDefault(s => s.Id == stage3.Id);

            Assert.NotNull(createdStage1);
            Assert.NotNull(createdStage2);
            Assert.NotNull(createdStage3);

            var createdStage11 = createdStage1.Children.FirstOrDefault(s => s.Id == childStage11.Id);
            var createdStage12 = createdStage1.Children.FirstOrDefault(s => s.Id == childStage12.Id);

            Assert.NotNull(createdStage11);
            Assert.NotNull(createdStage12);

            var createdStage111 = createdStage11.Children.FirstOrDefault(s => s.Id == childStage111.Id);

            Assert.NotNull(createdStage111);
        }

        [Fact]
        public async Task ChangeTreeParents_BaseTest()
        {
            // Arrange
            var tree = JToken.Parse("{ object: \"string\" }");

            Guid projectId = await api.Projects.CreateProject(counterpartyId).Id();
            Guid rootStageId1 = await api.Stages.CreateStage(projectId).Id();
            Guid rootStageId2 = await api.Stages.CreateStage(projectId).Id();
            Guid rootStageId3 = await api.Stages.CreateStage(projectId).Id();
            Guid childStageId1 = await api.Stages.CreateStage(projectId, rootStageId1).Id();
            Guid childStageId2 = await api.Stages.CreateStage(projectId, rootStageId2).Id();

            // Act
            var response = await api.Projects.ChangeTreeParents(
                new ChangeStagesTreeParentsModel
                {
                    ProjectId = projectId,
                    Tree = tree,
                    ParentMoves = new[]
                    {
                        // From To
                        new ParentMoveModel
                        {
                            StageId = childStageId1,
                            NewParentStageId = rootStageId2,
                            OldParentStageId = rootStageId1
                        },
                         // To Root
                        new ParentMoveModel
                        {
                            StageId = childStageId2,
                            NewParentStageId = null,
                            OldParentStageId = rootStageId2
                        },
                        // From Root
                        new ParentMoveModel
                        {
                            StageId = rootStageId3,
                            NewParentStageId = rootStageId2,
                            OldParentStageId = null
                        }
                    }
                });

            // Assert
            ResponseAssert.Ok(response);

            var recivedTree = await api.Projects.GetStageIndexesTree(projectId).Value();

            Assert.Equal(recivedTree.ToString(), tree.ToString());

            var receivedChildStage1 = await api.Stages.GetStageById(childStageId1).Value();
            var receivedChildStage2 = await api.Stages.GetStageById(childStageId2).Value();
            var receivedRootStage3 = await api.Stages.GetStageById(rootStageId3).Value();

            Assert.Equal(rootStageId2, receivedChildStage1.ParentId);
            Assert.NotEqual(rootStageId2, receivedChildStage2.ParentId);
            Assert.Equal(rootStageId2, receivedRootStage3.ParentId);
        }

        [Fact]
        public async Task SetPeriodToProjectWithStages_ProjectStartDateMoreStageStartDate_BadRequest()
        {
            // Arrange
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };
            Guid projectId = await api.Projects.CreateProject(projectToCreate).Id();
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            stageToCreate.StartDate = projectToCreate.StartDate.Value.AddDays(1);
            stageToCreate.EndDate = projectToCreate.EndDate.Value.AddDays(-1);
            var stage = await api.Stages.CreateStage(projectId, stageToCreate).Value();
            var projectToUpdate = projectToCreate.ToUpdate();

            // Act
            projectToUpdate.StartDate = stage.StartDate.AddDays(1);

            ActStarted();
            var response = await api.Projects.UpdateProject(projectId, projectToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task SetPeriodToProjectWithStages_ProjectEndDateLessStageEndDate_BadRequest()
        {
            // Arrange
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };
            Guid projectId = await api.Projects.CreateProject(projectToCreate).Id();
            var stageToCreate = ModelFactory.Create<CreateStageModel>();
            stageToCreate.StartDate = projectToCreate.StartDate.Value.AddDays(1);
            stageToCreate.EndDate = projectToCreate.EndDate.Value.AddDays(-1);
            var stage = await api.Stages.CreateStage(projectId, stageToCreate).Value();
            var projectToUpdate = projectToCreate.ToUpdate();

            // Act
            projectToUpdate.EndDate = stage.EndDate.AddDays(-1);

            ActStarted();
            var response = await api.Projects.UpdateProject(projectId, projectToUpdate);

            // Assert
            ResponseAssert.BadRequest(response);
        }

        [Fact]
        public async Task SetPeriodToProjectWithStages_ProjectPeriodMoreStagePeriod_NoContent()
        {
            // Arrange
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };
            Guid projectId = await api.Projects.CreateProject(projectToCreate).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();
            var projectToUpdate = projectToCreate.ToUpdate();

            // Act
            projectToUpdate.StartDate = stage.StartDate.AddDays(-1);
            projectToUpdate.EndDate = stage.EndDate.AddDays(1);

            var response = await api.Projects.UpdateProject(projectId, projectToUpdate);

            // Assert
            ResponseAssert.NoContent(response);
        }

        [Fact]
        public async Task SetPeriodToProjectWithDeletedStages_DeletedStageNotInfluence()
        {
            // Arrange
            var projectToCreate = ModelFactory.Create<ProjectPostModel>();
            projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };
            Guid projectId = await api.Projects.CreateProject(projectToCreate).Id();
            var stage = await api.Stages.CreateStage(projectId).Value();
            var projectToUpdate = projectToCreate.ToUpdate();

            await api.Stages.DeleteStage(stage.Id);

            // Act
            projectToUpdate.StartDate = stage.StartDate.AddDays(1);
            projectToUpdate.EndDate = stage.EndDate.AddDays(-1);

            var response = await api.Projects.UpdateProject(projectId, projectToUpdate);

            // Assert
            ResponseAssert.NoContent(response);
        }

        private bool AllProjectsReceived(IEnumerable<ProjectListModel> allProjects, params Guid[] guids)
        {
            return !allProjects.Select(p => p.Id).Except(guids).Any();
        }

        private void AssertContainsAllHeadersAndHaveValidValues(HttpResponseHeaders headers)
        {
            Assert.True(headers.Contains(PaginationHeader.Page));
            Assert.True(headers.Contains(PaginationHeader.PerPage));
            Assert.True(headers.Contains(PaginationHeader.Pages));
            Assert.True(headers.Contains(PaginationHeader.TotalItems));

            Assert.Single(headers.GetValues(PaginationHeader.Page));
            Assert.Single(headers.GetValues(PaginationHeader.PerPage));
            Assert.Single(headers.GetValues(PaginationHeader.Pages));
            Assert.Single(headers.GetValues(PaginationHeader.TotalItems));

            Assert.True(int.TryParse(headers.GetValues(PaginationHeader.Page).Single(), out int _));
            Assert.True(int.TryParse(headers.GetValues(PaginationHeader.PerPage).Single(), out int _));
            Assert.True(int.TryParse(headers.GetValues(PaginationHeader.Pages).Single(), out int _));
            Assert.True(int.TryParse(headers.GetValues(PaginationHeader.TotalItems).Single(), out int _));
        }

        private PaginationResult ExtractPaginationResult(HttpResponseHeaders headers)
        {
            return new PaginationResult
            {
                Page = int.Parse(headers.GetValues(PaginationHeader.Page).First()),
                PerPage = int.Parse(headers.GetValues(PaginationHeader.PerPage).First()),
                Pages = int.Parse(headers.GetValues(PaginationHeader.Pages).First()),
                TotalItems = int.Parse(headers.GetValues(PaginationHeader.TotalItems).First())
            };
        }

        private async Task CreateProjectsForPagination(int projectsCount)
        {
            for (int i = 0; i < projectsCount; i++)
            {
                var projectToCreate = ModelFactory.Create<ProjectPostModel>();
                projectToCreate.Customer = new CounterpartyModel { Id = counterpartyId };

                await api.Projects.CreateProject(projectToCreate);
            }
        }

        private static bool EqualProjects(ProjectPostModel expected, ProjectGetModel actual)
        {
            return expected.Code == actual.Code &&
                    expected.EndDate == actual.EndDate &&
                    expected.Income == actual.Income &&
                    expected.Name == actual.Name &&
                    expected.StartDate == actual.StartDate;
        }
    }
}
