using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabRoles
{
    public class UsersAdminPageTabRolesRow : NestedPageObject
    {
        private const string checkboxTag = "mat-checkbox";
        private const string nameTag = "div:nth-child(1)";

        private readonly UsersAdminPageTabRolesCell[] cells;
        public UsersAdminPageTabRolesRow(IWebDriver webDriver, IWebElement selfElement, 
            UsersAdminPageTabRolesTableHeader tableHeader) : base(webDriver, selfElement)
        {
            cells = new UsersAdminPageTabRolesCell[tableHeader.ColumnsCount];
            IWebElement[] cellElements = selfElement
                .FindElements(By.CssSelector(checkboxTag))
                .ToArray();

            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = new UsersAdminPageTabRolesCell(driver, cellElements[i], tableHeader.GetRoleForColumnOfIndex(i));
            }
        }

        public string Name => selfElement.FindElement(By.CssSelector(nameTag)).Text;

        public UsersAdminPageTabRolesTable SetRoles(params VectorRole[] roles)
        {
            IList<UsersAdminPageTabRolesCell> neededCells = GetCellsOfRoles(roles);
            foreach (UsersAdminPageTabRolesCell cell in neededCells)
            {
                cell.SetRole();
            }
            return new AdminPage(driver).OpenUsersAdminPageTab().GetRolesTable();
        }

        public UsersAdminPageTabRolesTable RemoveRoles(params VectorRole[] roles)
        {
            IList<UsersAdminPageTabRolesCell> neededCells = GetCellsOfRoles(roles);
            foreach (UsersAdminPageTabRolesCell cell in neededCells)
            {
                cell.RemoveRole();
            }
            return new AdminPage(driver).OpenUsersAdminPageTab().GetRolesTable();
        }

        public IList<VectorRole> GetRoles()
        {
            return cells
                .Where(cell => cell.RoleIsSet())
                .Select(cell => cell.CellRole)
                .ToArray();
        }

        private IList<UsersAdminPageTabRolesCell> GetCellsOfRoles(params VectorRole[] roles)
        {
            UsersAdminPageTabRolesCell[] neededCells = new UsersAdminPageTabRolesCell[roles.Length];
            for (int i = 0; i < neededCells.Length; i++)
            {
                neededCells[i] = cells.Where(cell => cell.CellRole == roles[i]).FirstOrDefault();
            }
            return neededCells;
        }
    }
}
