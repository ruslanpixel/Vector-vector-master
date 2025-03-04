using MeisterSoft.Vector.Autotests.PageObject.Cards;
using MeisterSoft.Vector.Autotests.PageObject.ModalPages;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using OpenQA.Selenium;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MeisterSoft.Vector.Autotests.PageObject.Tabs.AdminPageTabs
{
    public class ServiceTasksAdminPageTab : NestedPageObject
    {
        private const string createServiceTaskButtonTag = "app-fixed-add-button > button";
        private const string listOfServiceTaskTag = "app-admin-panel-service-tasks-page";
        private const string serviceTaskEditButtonTag = "mat-card-actions > button";
        private const string serviceTaskCardsTag = "app-service-task-card";
        private const string serviceTaskCodeAndName = "app-service-task-card:nth-child(1) > mat-card > mat-card-title";
        private const string serviceTaskDescription = "app-service-task-card:nth-child(1) > mat-card > mat-card-content > p";

        public ServiceTasksAdminPageTab(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
        }

        public ServiceTaskCreationModalPage OpenServiceTaskCreationModalPage()
        {
            Click(driver.FindElement(By.CssSelector(createServiceTaskButtonTag)));
            return new ServiceTaskCreationModalPage(driver, this);
        }

        public List<AdminPageServiceTaskCard> GetServiceTaskList()
        {
            var listOfServiceTaskWebElements = driver.FindElements(By.CssSelector(serviceTaskCardsTag));

            var listOfServiceTask = new List<AdminPageServiceTaskCard>();
            foreach (var webElement in listOfServiceTaskWebElements)
            {
                var taskCard = new AdminPageServiceTaskCard(driver, webElement);
                listOfServiceTask.Add(taskCard);
            }

            return listOfServiceTask;
        }

        public int CountServiceTask()
        {
            return driver.FindElements(By.CssSelector(serviceTaskCardsTag)).Count;
        }

        public ServiceTaskCreationModalPage ClickEditButton()
        {
            Click(driver.FindElement(By.CssSelector(serviceTaskEditButtonTag)));
            return new ServiceTaskCreationModalPage(driver, this);
        }

        public string GetServiceTaskCode()
        {
            var codeAndName = GetServiceTaskCodeAndName();

            return codeAndName.Substring(0, 2);
        }

        public string GetServiceTaskName()
        {
            var codeAndName = GetServiceTaskCodeAndName();

            return codeAndName.Substring(5);
        }

        private string GetServiceTaskCodeAndName()
        {
            return driver.FindElement(By.CssSelector(serviceTaskCodeAndName)).GetProperty("outerText");
        }

        public string GetServiceTaskDescription()
        {
            return driver.FindElement(By.CssSelector(serviceTaskDescription)).GetProperty("outerText");
        }

    }
}
