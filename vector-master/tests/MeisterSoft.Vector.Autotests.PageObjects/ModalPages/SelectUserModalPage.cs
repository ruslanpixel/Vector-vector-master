using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Lists;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Autotests.PageObjects.ModalPages
{
    public class SelectUserModalPage : PageObjectBase
    {
        private const string selfTag = "app-add-employees";
        private const string usersListTag = "mat-selection-list";
        public SelectUserModalPage(IWebDriver webDriver) : base(webDriver)
        {
            WaitInElement(selfTag, InputTag);
        }

        private void ClickButton(int buttonIndex)
        {
            Click(driver.FindElements(By.CssSelector($"{selfTag} {ButtonTag}"))[buttonIndex]);
        }

        private void ClickApplyButton() => ClickButton(1);

        private void ClickCancelButton() => ClickButton(0);

        public SelectUsersModalPageUsersList GetUsersList() => new SelectUsersModalPageUsersList(driver,
            Wait(driver.FindElement(By.CssSelector(usersListTag))));

        public AdminPageEmployeeList ChooseUserInList(int number)
        {
            var selectedUsersList = GetUsersList();
            selectedUsersList.ChooseUsers(number);
            ClickApplyButton();

            return new AdminPageEmployeeList(driver, Wait("app-employees-list"));
        }
    }
}
