using MeisterSoft.Vector.Autotests.PageObjects.Common;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers
{
    public class UsersAdminPageTabUsersTableRowTextCell : NestedPageObject
    {
        public UsersAdminPageTabUsersTableRowTextCell(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
        }

        public string Content => selfElement.Text;
    }
}
