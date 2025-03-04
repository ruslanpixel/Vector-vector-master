using MeisterSoft.Vector.Application.Models.Users;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabRoles
{
    public class UsersAdminPageTabRolesTable : NestedPageObject
    {
        private const string rowTag = ".editor-content-row";
        private const string headerTag = ".editor-header-row";

        private readonly UsersAdminPageTabRolesTableHeader header;
        private readonly List<UsersAdminPageTabRolesRow> rows = new List<UsersAdminPageTabRolesRow>();
        private readonly ItemsLoadingMode loadingMode;

        public UsersAdminPageTabRolesTable(IWebDriver webDriver, IWebElement selfElement, ItemsLoadingMode loadingMode)
            : base(webDriver, selfElement)
        {
            header = new UsersAdminPageTabRolesTableHeader(driver, selfElement.FindElement(By.CssSelector(headerTag)));
            this.loadingMode = loadingMode;
            InitializeRows(loadingMode);
        }

        public IList<VectorRole> GetRolesForUser(ShortUserModel user)
        {
            return GetRowOfUser(user).GetRoles();
        }

        public UsersAdminPageTabRolesTable SetRolesForUser(ShortUserModel user, params VectorRole[] roles)
        {
            return GetRowOfUser(user).SetRoles(roles);
        }

        public UsersAdminPageTabRolesTable RemoveRolesForUser(ShortUserModel user, params VectorRole[] roles)
        {
            return GetRowOfUser(user).RemoveRoles(roles);
        }

        public UsersAdminPageTabRolesTable ReloadTableWithMode(ItemsLoadingMode loadingMode)
        {
            return new AdminPage(driver).OpenUsersAdminPageTab().GetRolesTable(loadingMode);
        }

        private UsersAdminPageTabRolesRow GetRowOfUser(ShortUserModel user)
        {
            if (loadingMode != ItemsLoadingMode.Full)
            {
                return ReloadTableWithMode(ItemsLoadingMode.Full).GetRowOfUser(user);
            }
            return rows.Where(row => row.Name == user.DisplayName).FirstOrDefault();
        }

        private void InitializeRows(ItemsLoadingMode loadingMode)
        {
            if (loadingMode == ItemsLoadingMode.None)
            {
                return;
            }

            WaitInElement(selfElement, headerTag);
            IWebElement[] rowsElements = selfElement
                .FindElements(By.CssSelector(rowTag))
                .ToArray();

            if (rowsElements.Any())
            {
                if (loadingMode == ItemsLoadingMode.Full)
                {
                    foreach (IWebElement rowElement in rowsElements)
                    {
                        rows.Add(new UsersAdminPageTabRolesRow(driver, rowElement, header));
                    }
                }
                else
                {
                    rows.Add(new UsersAdminPageTabRolesRow(driver, rowsElements.First(), header));
                }
            }
        }
    }
}
