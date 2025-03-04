using MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers.Enums;
using OpenQA.Selenium;
using System;

namespace MeisterSoft.Vector.Autotests.PageObjects.Tables.UsersAdminPageTabUsers
{
    public class UserAdminPageUsersTableRowUserTypeCell : UsersAdminPageTabUsersTableRowTextCell
    {
        public UserAdminPageUsersTableRowUserTypeCell(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
        }

        public UserType GetUserType()
        {
            var type = Enum.Parse(typeof(UserType), Content);
            if (type is null)
            {
                throw new Exception($"Unable to parse '{Content}' string as user Type!");
            }
            return (UserType)type;
        }
    }
}
