using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Lists;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs
{
    public class TeamsAdminPageTab : NestedPageObject
    {
        private const string groupsListTag = "app-teams-list";
        private const string employeesListTag = "app-employees-list";

        public TeamsAdminPageTab(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            Wait(employeesListTag);
        }

        public AdminPageTeamsList GetTeamsList()
        {
            return new AdminPageTeamsList(driver, Wait(groupsListTag));
        }


        public AdminPageEmployeeList GetEmployeeList()
        {
            return new AdminPageEmployeeList(driver, Wait(employeesListTag));
        }

    }
}
