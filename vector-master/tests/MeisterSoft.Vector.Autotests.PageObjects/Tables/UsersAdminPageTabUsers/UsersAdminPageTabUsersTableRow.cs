using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers.Enums;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers
{
    public class UsersAdminPageTabUsersTableRow : NestedPageObject
    {
        private const string tableCellTag = "td";
        private const string loginCellClassTag = "userName";
        private const string nameCellClassTag = "sortableName";
        private const string emailCellClassTag = "email";
        private const string rolesCellClassTag = "roles";
        private const string userTypeCellClassTag = "userType";

        private readonly UsersAdminPageTabUsersTableRowTextCell loginCell;
        private readonly UsersAdminPageTabUsersTableRowTextCell nameCell;
        private readonly UsersAdminPageTabUsersTableRowTextCell emailCell;
        private readonly UsersAdminPageTabUsersTableRowRolesCell permissionsCell;
        private readonly UserAdminPageUsersTableRowUserTypeCell userTypeCell;

        public UsersAdminPageTabUsersTableRow(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            IWebElement[] cellElements = selfElement
                .FindElements(By.CssSelector(tableCellTag))
                .ToArray();

            loginCell = new UsersAdminPageTabUsersTableRowTextCell(driver, GetCellElementOfType(cellElements, loginCellClassTag));
            nameCell = new UsersAdminPageTabUsersTableRowTextCell(driver, GetCellElementOfType(cellElements, nameCellClassTag));
            emailCell = new UsersAdminPageTabUsersTableRowTextCell(driver, GetCellElementOfType(cellElements, emailCellClassTag));
            permissionsCell = new UsersAdminPageTabUsersTableRowRolesCell(driver, GetCellElementOfType(cellElements, rolesCellClassTag));
            userTypeCell = new UserAdminPageUsersTableRowUserTypeCell(driver, GetCellElementOfType(cellElements, userTypeCellClassTag));
        }

        public string Login => loginCell.Content;

        public string Name => nameCell.Content;

        public string Email => emailCell.Content;

        public IList<VectorRole> GetRoles() => permissionsCell.GetRoles();

        public UserType GetUserType() => userTypeCell.GetUserType();

        private IWebElement GetCellElementOfType(IList<IWebElement> allElements, string classTag)
        {
            return allElements.Where(el => el.GetAttribute("class").Contains(classTag)).FirstOrDefault();
        }

        public override string ToString()
        {
            return $"Users table row: Login: '{Login}', User Name: '{Name}'";
        }
    }
}
