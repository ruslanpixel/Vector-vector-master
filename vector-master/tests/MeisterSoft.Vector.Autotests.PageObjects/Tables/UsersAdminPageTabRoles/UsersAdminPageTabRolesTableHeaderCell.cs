using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Tables.Helpers;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabRoles
{
    public class UsersAdminPageTabRolesTableHeaderCell : NestedPageObject
    {
        public VectorRole ColumnRole { get; }

        public UsersAdminPageTabRolesTableHeaderCell(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            ColumnRole = GetRoleForColumn();
        }

        private VectorRole GetRoleForColumn()
        {
            return StringToVectorRoleConverter.Convert(selfElement.Text);       
        }
    }
}
