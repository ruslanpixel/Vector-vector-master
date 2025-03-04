using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.ServiceTasks;
using MeisterSoft.Vector.Application.Models.Users;
using MeisterSoft.Vector.Autotests.PageObject.Tabs.AdminPageTabs;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.Lists;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs;
using MeisterSoft.Vector.Autotests.Tests.Common;
using MeisterSoft.Vector.Autotests.Tools.Attributes;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using MeisterSoft.Vector.Autotests.Tools.Helpers;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.SetUp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tests
{
    [TestClass]
    public class AdminPanelTests : TestsBase
    {
        [ObservableTestMethod]
        public void CreateTeamByAdmin()
        {
            //Arrange
            AuthorizeThrougApiAs(VectorRole.Admin);
            string teamName = $"Team '{ValuesGenerator.GetUniqueString()}'";

            //Act
            AdminPageTeamsList teamsList = new AdminPage(driver)
                .OpenTeamsAdminPageTab()
                .GetTeamsList();

            int countBeforeTeamCreating = teamsList
                .GetTeamsCount();

            bool teamCreated = teamsList
                .CreateNewTeam(teamName)
                .GetAllTeamsNames()
                .Contains(teamName);

            int countAfterTeamCreating = teamsList
              .GetTeamsCount();

            //Assert 
            Assert.IsTrue(teamCreated);
            Assert.AreEqual(countBeforeTeamCreating + 1, countAfterTeamCreating);
        }

        [ObservableTestMethod]
        public async Task EditTeamNameByAdmin()
        {
            //Arrange
            TeamGetModel team = await new SetUpManager(modelsStorage)
            .AddTeam()
            .New()
            .Execute();

            AuthorizeThrougApiAs(VectorRole.Admin);
            string editedTeamName = $"{team.Name} Edited";

            //Act
            AdminPageTeamsList teamsList = new AdminPage(driver)
                .OpenTeamsAdminPageTab()
                .GetTeamsList();


            IList<string> names = teamsList
                .EditTeam(team.Name, editedTeamName)
                .GetAllTeamsNames();


            //Assert 
            Assert.IsTrue(names.Contains(editedTeamName));
            Assert.IsFalse(names.Contains(team.Name));
        }

        [ObservableTestMethod]
        public void EditTeamMembersByHR()
        {
            //Arrange
            AuthorizeThrougApiAs(VectorRole.HR);
            string teamName = $"Team '{ValuesGenerator.GetUniqueString()}'";
            TeamsAdminPageTab teamsTab = new AdminPage(driver)
                .OpenTeamsAdminPageTab()
                .GetTeamsList()
                .CreateNewTeam(teamName)
                .SelectTeamByName(teamName)
                .GetEmployeeList()
                .AddFirstUserInTeam();

            //Act
            int expectedCountOfUsers = teamsTab
                .GetTeamsList()
                .GetTeamCardByTeamName(teamName)
                .CountOfUsers;

            int actuallyCountOfUsers = teamsTab
                .GetTeamsList()
                .SelectTeamByName(teamName)
                .GetEmployeeList()
                .AddUserInTeam(3)
                .EmployeesInTeamCount();

            //Assert 
            Assert.AreEqual(expectedCountOfUsers + 1, actuallyCountOfUsers);
        }

        [ObservableTestMethod]
        public void AddUsersToTeamByAdmin()
        {
             //Arrange
             AuthorizeThrougApiAs(VectorRole.Admin);
             string teamName = $"Team '{ValuesGenerator.GetUniqueString()}'";
             TeamsAdminPageTab teamsTab = new AdminPage(driver)
                 .OpenTeamsAdminPageTab()
                 .GetTeamsList()
                 .CreateNewTeam(teamName)
                 .SelectTeamByName(teamName)
                 .GetEmployeeList()
                 .AddFirstUserInTeam();

              //Act
              int expectedCountOfUsers = teamsTab
                  .GetTeamsList()
                  .GetTeamCardByTeamName(teamName)
                  .CountOfUsers;

              int actuallyCountOfUsers = teamsTab
                  .GetTeamsList()
                  .SelectTeamByName(teamName)
                  .GetEmployeeList()
                  .EmployeesInTeamCount();

              //Assert 
              Assert.AreEqual(expectedCountOfUsers, actuallyCountOfUsers);

        }

        [ObservableTestMethod]
        public void ViewTeam()
        {
              //Arrange
              AuthorizeThrougApiAs(VectorRole.Admin);
              string teamName = $"Team '{ValuesGenerator.GetUniqueString()}'";
              TeamsAdminPageTab teamsTab = new AdminPage(driver)
                  .OpenTeamsAdminPageTab()
                  .GetTeamsList()
                  .CreateNewTeam(teamName)
                  .SelectTeamByName(teamName)
                  .GetEmployeeList()
                  .AddFirstUserInTeam();

              //Act
              int expectedCountOfUsers = teamsTab
                  .GetTeamsList()
                  .GetTeamCardByTeamName(teamName)
                  .CountOfUsers;

              int actuallyCountOfUsers = teamsTab
                  .GetTeamsList()
                  .SelectTeamByName(teamName)
                  .GetEmployeeList()
                  .EmployeesInTeamCount();

              //Assert 
              Assert.AreEqual(expectedCountOfUsers, actuallyCountOfUsers);

        }

        //Тест для проверки сетап менеджера
        [ObservableTestMethod]
        public async void SetUpTest()
        {
              SetUpManager setupManager = new SetUpManager(modelsStorage);

              TeamGetModel team = await setupManager
                  .AddTeam()
                  .New()
                  .Execute();

               IList<object> items = await setupManager
                  .AddFolder()
                  .New()
                  .WithSubFolder()
                  .New()
                  .WithMark()
                  .New()
                  .WIthTemplateTask()
                  .New()
                  .WithCompletePercentageSet(10)
                  .WithManHoursSetSet(10)
                  .And()
                  .WithTeam()
                  .FoundByName(team.Name)
                  .WithSubMarks(8)
                  .ExecuteAndGetAll();
              AuthorizeThrougApiAs(VectorRole.Economist);
              navigationPanel.OpenDirectoriesPage();
        }

        [ObservableTestMethod]
        public void CreateServiceTaskAsAdmin()
        {
              int countTasksBeforeCreating = 0;
              int countTasksAfterCreating = 0;
              string name = $"ST'{ValuesGenerator.GetUniqueString(10)}'";
              string description = $"{ValuesGenerator.GetUniqueString()}";
              string code = $"{ValuesGenerator.GetUniqueString(2)}";
              AuthorizeThrougApiAs(VectorRole.Admin);

              var adminTab = new AdminPage(driver)
                  .OpenServiceTasksAdminPageTab();
              countTasksBeforeCreating = adminTab
                  .CountServiceTask();
              countTasksAfterCreating = adminTab
                  .OpenServiceTaskCreationModalPage()
                  .CreateOrEditServiceTask(name, code, description)
                  .CountServiceTask();

              Assert.AreEqual(countTasksAfterCreating, countTasksBeforeCreating + 1);
        }

        [ObservableTestMethod]
        public void EditServiceTaskAsAdmin()
        {
              int countTasksBeforeEditing = 0;
              int countTasksAfterEditing = 0;
              string name = $"ST'{ValuesGenerator.GetUniqueString(10)}'";
              string description = $"{ValuesGenerator.GetUniqueString()}";
              string code = $"{ValuesGenerator.GetUniqueString(2)}";

              AuthorizeThrougApiAs(VectorRole.Admin);

              var adminTab = new AdminPage(driver)
                  .OpenServiceTasksAdminPageTab();
              countTasksBeforeEditing = adminTab
                  .CountServiceTask();
              countTasksAfterEditing = adminTab
                  .ClickEditButton()
                  .CreateOrEditServiceTask(name, code, description)
                  .CountServiceTask();

              Assert.AreEqual(countTasksAfterEditing, countTasksBeforeEditing);
              Assert.AreEqual(name, adminTab.GetServiceTaskName());
              Assert.AreEqual(code, adminTab.GetServiceTaskCode());
              Assert.AreEqual(description, adminTab.GetServiceTaskDescription());
        }

        [ObservableTestMethod]
        public void CancelServiceTaskEditing()
        {
              int countTasksBeforeEditing = 0;
              int countTasksAfterEditing = 0;
              string description = $"{ValuesGenerator.GetUniqueString()}";
              string code = $"{ValuesGenerator.GetUniqueString(2)}";
              string name = $"ST'{ValuesGenerator.GetUniqueString(10)}'";
              AuthorizeThrougApiAs(VectorRole.Admin);
              var adminTab = new AdminPage(driver)

              .OpenServiceTasksAdminPageTab()
              .ClickEditButton()
              .CancelEditing(name, code, description);

              Assert.AreNotEqual(name, adminTab.GetServiceTaskName());
              Assert.AreNotEqual(code, adminTab.GetServiceTaskCode());
              Assert.AreNotEqual(description, adminTab.GetServiceTaskDescription());
              Assert.AreEqual(countTasksAfterEditing, countTasksBeforeEditing);
        }

        [ObservableTestMethod]
        public void CreateServiceTaskAsHR()
        {
              int countTasksBeforeCreating = 0;
              int countTasksAfterCreating = 0;
              string name = $"ST'{ValuesGenerator.GetUniqueString(10)}'";
              string description = $"{ValuesGenerator.GetUniqueString()}";
              string code = $"{ValuesGenerator.GetUniqueString(2)}";
              AuthorizeThrougApiAs(VectorRole.HR);

              var adminTab = new AdminPage(driver)
                  .OpenServiceTasksAdminPageTab();
              countTasksBeforeCreating = adminTab
                  .CountServiceTask();
              countTasksAfterCreating = adminTab
                  .OpenServiceTaskCreationModalPage()
                  .CreateOrEditServiceTask(name, code, description)
                  .CountServiceTask();

              Assert.AreEqual(countTasksAfterCreating, countTasksBeforeCreating + 1);
        }

        [ObservableTestMethod]
        public void EditServiceTaskAsHR()
        {
              int countTasksBeforeEditing = 0;
              int countTasksAfterEditing = 0;
              string name = $"{ValuesGenerator.GetUniqueString()}";
              string description = $"{ValuesGenerator.GetUniqueString()}";
              string code = $"{ValuesGenerator.GetUniqueString(2)}";
              AuthorizeThrougApiAs(VectorRole.HR);

              var adminTab = new AdminPage(driver)
                  .OpenServiceTasksAdminPageTab();
              countTasksBeforeEditing = adminTab
                  .CountServiceTask();
              countTasksAfterEditing = adminTab
                  .ClickEditButton()
                  .CreateOrEditServiceTask(name, code, description)
                  .CountServiceTask();

              Assert.AreEqual(name, adminTab.GetServiceTaskName());
              Assert.AreEqual(code, adminTab.GetServiceTaskCode());
              Assert.AreEqual(description, adminTab.GetServiceTaskDescription());
              Assert.AreEqual(countTasksAfterEditing, countTasksBeforeEditing);
        }




    }
}
