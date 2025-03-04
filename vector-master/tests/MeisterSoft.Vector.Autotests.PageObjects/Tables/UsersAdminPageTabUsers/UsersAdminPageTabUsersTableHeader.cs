using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using OpenQA.Selenium;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers
{
    public class UsersAdminPageTabUsersTableHeader : NestedPageObject
    {
        private const string headerCellTag = "th";
        private const string loginCellClassTag = "userName";
        private const string nameCellClassTag = "sortableName";
        private const string emailCellClassTag = "email";
        private const string rolesCellClassTag = "roles";
        private const string userTypeCellClassTag = "userType";

        public UsersAdminPageTabUsersTableHeader(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            WaitInElement(selfElement, headerCellTag);
        }

        public UsersAdminPageTabUsersTable SortTableByLogin()
        {
            return SortTableBy(loginCellClassTag);
        }

        public UsersAdminPageTabUsersTable SortTableByName()
        {
            return SortTableBy(nameCellClassTag);
        }

        public UsersAdminPageTabUsersTable SortTableByEmail()
        {
            return SortTableBy(emailCellClassTag);
        }

        public UsersAdminPageTabUsersTable SortTableByRoles()
        {
            return SortTableBy(rolesCellClassTag);
        }

        public UsersAdminPageTabUsersTable SortTableByUserType()
        {
            return SortTableBy(userTypeCellClassTag);
        }

        private UsersAdminPageTabUsersTable SortTableBy(string cellTypeToSort)
        {
            IWebElement neededCell =
                selfElement
                .FindElements(By.CssSelector(headerCellTag))
                .Where(cell => cell.GetAttribute("class")
                .Contains(cellTypeToSort))
                .FirstOrDefault();

            Click(neededCell);

            return new AdminPage(driver).OpenUsersAdminPageTab().GetUsersTable();
        }
    }
}
