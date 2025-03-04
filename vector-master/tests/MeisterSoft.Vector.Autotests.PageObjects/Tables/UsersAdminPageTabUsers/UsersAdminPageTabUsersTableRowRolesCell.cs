using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Tables.Helpers;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers
{
    public class UsersAdminPageTabUsersTableRowRolesCell : NestedPageObject
    {
        public UsersAdminPageTabUsersTableRowRolesCell(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
        }

        public IList<VectorRole> GetRoles()
        {
            IWebElement[] cellSpans = selfElement.FindElements(By.CssSelector(SpanTag)).ToArray();
            VectorRole[] roles;
            if (cellSpans.Any())
            {
                string[] rolesNames = cellSpans
                    .Select(span => span.Text)
                    .Where(str => str.Length > 1)
                    .ToArray();

                roles = new VectorRole[rolesNames.Length];
                for (int i = 0; i < roles.Length; i++)
                {
                    roles[i] = ConvertNameToRole(GetRolenameFormated(rolesNames[i]));
                }
            }
            else
            {
                roles = new VectorRole[0];
            }
            return roles;
        }

        private VectorRole ConvertNameToRole(string roleName)
        {
            return StringToVectorRoleConverter.Convert(roleName); 
        }

        private string GetRolenameFormated(string roleName)
        {
            if (!char.IsLetter(roleName.Last()))
            {
                roleName = roleName.Remove(roleName.Length - 1);
            }
            return roleName;
        }
    }
}
