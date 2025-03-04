using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabRoles
{
    public class UsersAdminPageTabRolesTableHeader : NestedPageObject
    {
        private const string cellTag = ".ng-star-inserted";

        private readonly UsersAdminPageTabRolesTableHeaderCell[] cells;

        public UsersAdminPageTabRolesTableHeader(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            IWebElement[] elements = selfElement.FindElements(By.CssSelector(cellTag)).ToArray();
            cells = new UsersAdminPageTabRolesTableHeaderCell[elements.Length];
            for (int i = 0; i < elements.Length; i++)
            {
                cells[i] = new UsersAdminPageTabRolesTableHeaderCell(driver, elements[i]);
            }
        }

        public int ColumnsCount => cells.Length;

        public int GetIndexOfColumnOfRole(VectorRole role)
        {
            return Array
                .IndexOf(cells, cells.Where(cell => cell.ColumnRole == role)
                .FirstOrDefault());
        }

        public VectorRole GetRoleForColumnOfIndex(int index) => cells[index].ColumnRole;
    }
}
