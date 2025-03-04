using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.Panels;
using MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabRoles;
using MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers;
using MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers.Enums;
using OpenQA.Selenium;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs
{
    public class UsersAdminPageTab : NestedPageObject
    {
        private const string tablesControlPanelTag = ".mat-toolbar";
        private const string usersTableTag = "table";
        private const string rolesTableTag = ".role-editor";

        private readonly UsersTabMode currentTabMode;

        public UsersAdminPageTab(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            currentTabMode = GetTabMode();
        }

        public UsersAdminPageTabTablesControlPanel GetTablesControlPanel()
        {
            return new UsersAdminPageTabTablesControlPanel(driver, WaitInElement(selfElement, tablesControlPanelTag));
        }

        public UsersAdminPageTabUsersTable GetUsersTable(ItemsLoadingMode loadingMode = ItemsLoadingMode.FirstOnly)
        {
            if (currentTabMode != UsersTabMode.UsersTable)
            {
                return GetTablesControlPanel().SwitchModes().GetUsersTable(loadingMode);
            }
            return new UsersAdminPageTabUsersTable(driver, WaitInElement(selfElement, usersTableTag), loadingMode);
        }

        public UsersAdminPageTabRolesTable GetRolesTable(ItemsLoadingMode loadingMode = ItemsLoadingMode.FirstOnly)
        {
            if (currentTabMode != UsersTabMode.RolesTable)
            {
                return GetTablesControlPanel().SwitchModes().GetRolesTable(loadingMode);
            }
            return new UsersAdminPageTabRolesTable(driver, WaitInElement(selfElement, rolesTableTag), loadingMode);
        }

        private UsersTabMode GetTabMode()
        {
            WaitInElement(selfElement, tablesControlPanelTag);
            if (selfElement.FindElements(By.CssSelector(usersTableTag)).Any())
            {
                return UsersTabMode.UsersTable;
            }
            else
            {
                return UsersTabMode.RolesTable;
            }
        }
    }
}
