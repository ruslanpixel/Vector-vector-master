using MeisterSoft.Vector.Application.Models.Users;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers
{
    public class UsersAdminPageTabUsersTable : NestedPageObject
    {
        private const string tableHedaerTag = "thead";
        private const string tableBodyTag = "tbody";
        private const string tableRowTag = "tr";

        private readonly List<UsersAdminPageTabUsersTableRow> rows = new List<UsersAdminPageTabUsersTableRow>();
        private readonly UsersAdminPageTabUsersTableHeader header;

        public UsersAdminPageTabUsersTable(IWebDriver webDriver, IWebElement selfElement, ItemsLoadingMode loadingMode) 
            : base(webDriver, selfElement)
        {
            header = new UsersAdminPageTabUsersTableHeader(driver, WaitInElement(selfElement, tableHedaerTag));
            InitializeRows(loadingMode);
        }

        public UsersAdminPageTabUsersTableHeader Header => header;

        public bool TableContainsUser(ShortUserModel userToFind)
        {
            return rows.Where(row => row.Login == userToFind.UserName
            && row.Name == userToFind.DisplayName
            && row.Email == userToFind.Email)
                .Any();
        }

        public int GetRowsCount() => rows.Count;

        public IList<VectorRole> GetUserRoles(string userLogin)
        {
            return rows
                .Where(user => user.Login == userLogin)
                .FirstOrDefault()
                .GetRoles();
        }

        public IList<VectorRole> GetUserRoles(int userIndex)
        {
            return rows[userIndex].GetRoles();
        }

        public UsersAdminPageTabUsersTable ReloadTableWithMode(ItemsLoadingMode loadingMode)
        {
            return new AdminPage(driver).OpenUsersAdminPageTab().GetUsersTable(loadingMode);
        }

        private void InitializeRows(ItemsLoadingMode loadingMode)
        {
            if (loadingMode == ItemsLoadingMode.None)
            {
                return;
            }

            WaitInElement(selfElement, tableBodyTag);

            IWebElement[] rowsElements = selfElement
                .FindElements(By.CssSelector($"{tableBodyTag} {tableRowTag}"))
                .ToArray();

            if (rowsElements.Any())
            {
                if (loadingMode == ItemsLoadingMode.Full)
                {
                    foreach (IWebElement rowElement in rowsElements)
                    {
                        rows.Add(new UsersAdminPageTabUsersTableRow(driver, rowElement));
                    }
                }
                else
                {
                    rows.Add(new UsersAdminPageTabUsersTableRow(driver, rowsElements.First()));
                }
            }
        }
    }
}
