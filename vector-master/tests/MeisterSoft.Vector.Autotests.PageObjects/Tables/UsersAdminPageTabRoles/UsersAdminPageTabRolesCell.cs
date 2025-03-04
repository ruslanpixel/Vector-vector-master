using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabRoles
{
    public class UsersAdminPageTabRolesCell : NestedPageObject
    {
        private const string checkboxTag = "mat-checkbox";
        private const string isChekedTagAppendix = "-checked";

        public VectorRole CellRole { get; }

        public UsersAdminPageTabRolesCell(IWebDriver webDriver, IWebElement selfElement, VectorRole cellRole) 
            : base(webDriver, selfElement)
        {
            CellRole = cellRole;
        }

        public bool RoleIsSet()
        {
            string classString = selfElement.GetAttribute("class");
            return selfElement.GetAttribute("class").Contains($"{checkboxTag}{isChekedTagAppendix}");
        }

        public void SetRole()
        {
            if(!RoleIsSet())
            {
                ClickCheckbox();
            }
        }

        public void RemoveRole()
        {
            if (RoleIsSet())
            {
                ClickCheckbox();
            }
        }

        private void ClickCheckbox()
        {
            Click(selfElement);
        }
    }
}
