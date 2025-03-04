using MeisterSoft.Vector.Autotests.PageObject.Tabs.AdminPageTabs;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Pages.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs;
using MeisterSoft.Vector.Autotests.Tools;
using OpenQA.Selenium;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Pages
{
    public class AdminPage : PageObjectBase
    {
        private const string tabButtonTag = "nav a";
        private const string activetabButtonTag = ".mat-tab-label-active";
        private const string referenceUrlAttributeTag = "href";

        private const string usersPageTabTag = "app-users-page-container";
        private const string teamsPageTabTag = "app-teams-page-container";
        private const string schedulePageTabTag = "app-admin-panel-schedule-page";
        private const string serviceTasksPageTabTag = "app-admin-panel-service-tasks-page";
        private const string adminPanelDomainUrlPostfix = "admin-panel/";

        public AdminPageMode AdminPageMode { get; private set; }
        public AdminPage(IWebDriver webDriver) : base(webDriver)
        {
            Wait(activetabButtonTag);
            AdminPageMode = GetAdminPageMode();
        }

        private IWebElement[] GetTabButtons() => driver.FindElements(By.CssSelector(tabButtonTag)).ToArray();

        public AdminPageMode GetAdminPageMode()
        {
            string referenceUrl = driver
                .FindElement(By.CssSelector(activetabButtonTag))
                .GetAttribute(referenceUrlAttributeTag)
                .Replace($"{Settings.Domain}{adminPanelDomainUrlPostfix}", string.Empty);

            switch (referenceUrl)
                {
                case "users":
                    return AdminPageMode.Users;
                case "teams":
                    return AdminPageMode.Teams;
                case "schedule":
                    return AdminPageMode.Schedule;
                case "service-tasks":
                    return AdminPageMode.ServiceTasks;
                default:
                    throw new Exception($"Mode for '{referenceUrl}' not found!");
            }

        }

        public UsersAdminPageTab OpenUsersAdminPageTab()
        {
            if(AdminPageMode != AdminPageMode.Users)
            {
                SwitchToTab(AdminPageMode.Users);
            }
            return new UsersAdminPageTab(driver, (driver.FindElement(By.CssSelector(usersPageTabTag))));
        }

        public TeamsAdminPageTab OpenTeamsAdminPageTab()
        {
            if (AdminPageMode != AdminPageMode.Teams)
            {
                SwitchToTab(AdminPageMode.Teams);
            }
            return new TeamsAdminPageTab(driver, Wait(teamsPageTabTag));
        }

        public ScheduleAdminPageTab OpenScheduleAdminPageTab()
        {
            if (AdminPageMode != AdminPageMode.Schedule)
            {
                SwitchToTab(AdminPageMode.Schedule);
            }
            return new ScheduleAdminPageTab(driver, (driver.FindElement(By.CssSelector(schedulePageTabTag))));
        }

        public ServiceTasksAdminPageTab OpenServiceTasksAdminPageTab()
        {
            if (AdminPageMode != AdminPageMode.ServiceTasks)
            {
                SwitchToTab(AdminPageMode.ServiceTasks);
            }
            return new ServiceTasksAdminPageTab(driver, (driver.FindElement(By.CssSelector(serviceTasksPageTabTag))));
        }


        private IWebElement GetTabButton(AdminPageMode neededMode)
        {
            string neededModeName = (neededMode != AdminPageMode.ServiceTasks)
                ? neededMode.ToString().ToLower()
                : neededMode.ToString().ToLower().Replace("tasks", "-tasks");

               return GetTabButtons().Where(but => but
                .GetAttribute(referenceUrlAttributeTag)
                .Contains(neededModeName)).FirstOrDefault();
        }

        private void SwitchToTab(AdminPageMode tabMode)
        {
            IWebElement usersTabButton = GetTabButton(tabMode);
            Click(usersTabButton);
            Waiter.Until(drv => usersTabButton.GetAttribute("class").Contains(activetabButtonTag.Remove(0, 1)));
            AdminPageMode = GetAdminPageMode();
        }

    }
}
