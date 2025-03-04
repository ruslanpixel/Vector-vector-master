using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using OpenQA.Selenium;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Panels
{
    public class NavigationPanel : PageObjectBase
    {
        private const string navigationPanelTag = ".mat-toolbar-row";
        private const string logoutButtonTag = "button.mat-icon-button > span > mat-icon";
        private const string userAvatarTag = "mat-toolbar-row > button.mat-icon-button";
        private const string userNameTag = "mat-toolbar-row > button.mat-icon-button";

        //Поиск кнопок будет осуществляться по тексту в них, написать иную надежную привязку,
        //учитывая разные панели для разных разрешений, воможным не представляется. 
        private const string planningButtonText = "Планирование";
        private const string timeSheetButtonText = "Учет трудозатрат";
        private const string projectsButtonText = "Управление проектами";
        private const string adminButtonText = "Панель администрирования";
        private const string employeeControlButtonText = "Контроль сотрудников";
        private const string workPlanButtonText = "План работ";
        private const string directoriesButtonText = "Справочники";


        public NavigationPanel(IWebDriver webDriver) : base(webDriver)
        {
            Wait($"{navigationPanelTag} {logoutButtonTag}");
        }

        public bool UserNameIsDisplayed()
        {
            return driver.FindElements(By.CssSelector(userNameTag)).Any();
        }

        public bool UserAvatarIsDisplayed()
        {
            return driver.FindElements(By.CssSelector(userAvatarTag)).Any();
        }

        public LoginPage LogOut()
        {
            Click(logoutButtonTag);
            return new LoginPage(driver);
        }

        public PlanningPage OpenPlanningPage()
        {
            Click(GetButton(planningButtonText));
            return new PlanningPage(driver);
        }

        public TimeSheetPage OpenTimeSheet()
        {
            Click(GetButton(timeSheetButtonText));
            return new TimeSheetPage(driver);
        }

        public ProjectsPage OpenProjectsPage()
        {
            Click(GetButton(projectsButtonText));
            return new ProjectsPage(driver);
        }

        public AdminPage OpenAdminPage()
        {
            Click(GetButton(adminButtonText));
            return new AdminPage(driver);
        }

        public EmployeeControlPage OpenEmployeeControlPage()
        {
            Click(GetButton(employeeControlButtonText));
            return new EmployeeControlPage(driver);
        }

        public WorkPlanPage OpenWorkPlanPage()
        {
            Click(GetButton(workPlanButtonText));
            return new WorkPlanPage(driver);
        }

        public DirectoriesPage OpenDirectoriesPage()
        {
            Click(GetButton(directoriesButtonText));
            return new DirectoriesPage(driver);
        }

        private IWebElement GetButton(string buttonText)
        {
            IWebElement neeedButton = GetButtons()
                .Where(but => but.FindElement(By.CssSelector(SpanTag))
                .Text == buttonText)
                .FirstOrDefault();

            if(neeedButton == null)
            {
                throw new Exception($"Button '{buttonText}' was not found on panel!");
            }

            return neeedButton;
        }

        private IWebElement[] GetButtons() => GetSelf().FindElements(By.CssSelector(ButtonTag)).ToArray();

        private IWebElement GetSelf() => driver.FindElement(By.CssSelector(navigationPanelTag));
    }
}
