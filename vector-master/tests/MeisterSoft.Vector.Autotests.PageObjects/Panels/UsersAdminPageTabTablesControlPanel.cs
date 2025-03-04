using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Panels
{
    public class UsersAdminPageTabTablesControlPanel : NestedPageObject
    {
        private const string searchUsersInputTag = ".mat-form-field";

        public UsersAdminPageTabTablesControlPanel(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            WaitInElement(selfElement, searchUsersInputTag);
        }

        public UsersAdminPageTab ApplyUserFilter(UserModel userToFind)
        {
            return ApplyUserFilter(userToFind.Name);
        }

        public UsersAdminPageTab ApplyUserFilter(string filterParameter)
        {
            SendKeysByUser(WaitInElement(selfElement, searchUsersInputTag), filterParameter);
            return new AdminPage(driver).OpenUsersAdminPageTab();
        }

        public UsersAdminPageTab SwitchModes()
        {
            Click(WaitInElement(selfElement, ButtonTag));
            return new AdminPage(driver).OpenUsersAdminPageTab();
        }
    }
}
