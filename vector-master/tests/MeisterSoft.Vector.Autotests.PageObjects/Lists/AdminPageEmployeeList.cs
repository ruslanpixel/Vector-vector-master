using MeisterSoft.Vector.Autotests.PageObjects.Cards;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.ModalPages;
using MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Lists
{
    public class AdminPageEmployeeList : NestedPageObject
    {
        private List<AdminPageEmployeeCard> employees = new List<AdminPageEmployeeCard>();
        private const string addUserButtonTag = "mat-toolbar > button";
        private const string userCardTag = "mat-list-item";

        public AdminPageEmployeeList(IWebDriver webDriver, IWebElement selfElement,
            ItemsLoadingMode loadingMode = ItemsLoadingMode.Full) : base(webDriver, selfElement)
        {
            WaitInElement(selfElement, addUserButtonTag);
            LoadUsersInTeam(loadingMode);
        }

        public List<AdminPageEmployeeCard> Employees => employees;

        public void LoadUsersInTeam(ItemsLoadingMode loadingMode)
        {
            employees.Clear();

            if (loadingMode == ItemsLoadingMode.None)
            {
                return;
            }
            WaitingInMilliseconds(500); //не успевает отрисовать пользователя в листе, прежде чем пойти считать людей в листе
            List<IWebElement> cardElements = selfElement.FindElements(By.CssSelector(userCardTag)).ToList();
            if (loadingMode == ItemsLoadingMode.Full)
            {
                foreach (IWebElement userElement in cardElements)
                {
                    employees.Add(new AdminPageEmployeeCard(driver, userElement));
                };
                return;
            }
            if (cardElements.Count == 0) throw new Exception("В группе нет людей, а ItemsLoadingMode.FirstOnly");
            if (loadingMode == ItemsLoadingMode.FirstOnly)
            {
                employees.Add(new AdminPageEmployeeCard(driver, cardElements.First()));
            }
        }

        public int EmployeesInTeamCount()
        {
            LoadUsersInTeam(ItemsLoadingMode.Full);

            return employees.Count();
        }

        public SelectUserModalPage OpenSelectUserModalPage()
        {
            Click(WaitInElement(selfElement, addUserButtonTag));
            return new SelectUserModalPage(driver);
        }

        public AdminPageEmployeeList AddUserInTeam(int number)
        {
            OpenSelectUserModalPage()
                .ChooseUserInList(number);

            return new AdminPageEmployeeList(driver, selfElement);
        }

        public TeamsAdminPageTab AddFirstUserInTeam()
        {
            OpenSelectUserModalPage()
                .ChooseUserInList(1);

            return new TeamsAdminPageTab(driver, selfElement);
        }

    }
}
